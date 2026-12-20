using System.Security.Cryptography;
using System.Text;

namespace CarLedger.Database.Shared.Security;

/// <summary>
/// Encrypts the sensitive columns (document numbers, owner names, read fields) with AES-256-GCM before they reach
/// the database. A stored value is base64 of: version (1 byte) | nonce (12) | tag (16) | ciphertext. The version
/// byte lets a future key rotation tell which key a value used; rotation itself is not implemented yet.
/// </summary>
public class DataProtector
{
    private const byte CurrentVersion = 1;
    private const int KeySize = 32;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private readonly byte[] encryptionKey;
    private readonly byte[] blindIndexKey;

    /// <summary>
    /// Creates the protector from the base64 key in <c>Encryption:Key</c> (32 random bytes).
    /// </summary>
    public DataProtector(string base64Key)
    {
        byte[] key;
        try
        {
            key = Convert.FromBase64String(base64Key);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Encryption:Key is not valid base64. Generate 32 random bytes in base64.");
        }

        if (key.Length != KeySize)
        {
            throw new InvalidOperationException("Encryption:Key must be exactly 32 bytes (44 characters in base64).");
        }

        encryptionKey = key;
        blindIndexKey = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes("carledger-blind-index"));
    }

    public string Protect(string plainText)
    {
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        byte[] payload = ProtectBytes(plainBytes);
        string stored = Convert.ToBase64String(payload);

        return stored;
    }

    public string Unprotect(string stored)
    {
        byte[] payload = Convert.FromBase64String(stored);
        byte[] plainBytes = UnprotectBytes(payload);
        string plainText = Encoding.UTF8.GetString(plainBytes);

        return plainText;
    }

    /// <summary>
    /// Encrypts a file. The result is: version (1 byte) | nonce (12) | tag (16) | ciphertext.
    /// </summary>
    public byte[] ProtectBytes(byte[] plainBytes)
    {
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] cipherBytes = new byte[plainBytes.Length];
        byte[] tag = new byte[TagSize];

        using AesGcm aes = new(encryptionKey, TagSize);
        aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

        byte[] payload = new byte[1 + NonceSize + TagSize + cipherBytes.Length];
        payload[0] = CurrentVersion;
        nonce.CopyTo(payload, 1);
        tag.CopyTo(payload, 1 + NonceSize);
        cipherBytes.CopyTo(payload, 1 + NonceSize + TagSize);

        return payload;
    }

    public byte[] UnprotectBytes(byte[] payload)
    {
        bool isTooShort = payload.Length < 1 + NonceSize + TagSize;
        if (isTooShort || payload[0] != CurrentVersion)
        {
            throw new CryptographicException("The stored value is not a protected value of a known version.");
        }

        byte[] nonce = payload[1..(1 + NonceSize)];
        byte[] tag = payload[(1 + NonceSize)..(1 + NonceSize + TagSize)];
        byte[] cipherBytes = payload[(1 + NonceSize + TagSize)..];
        byte[] plainBytes = new byte[cipherBytes.Length];

        using AesGcm aes = new(encryptionKey, TagSize);
        aes.Decrypt(nonce, cipherBytes, tag, plainBytes);

        return plainBytes;
    }

    /// <summary>
    /// Keyed hash of a value (blind index): the same input always gives the same output, so a unique index can
    /// work on an encrypted column without decrypting. The input is trimmed and compared in upper case.
    /// </summary>
    public string ComputeBlindIndex(string value)
    {
        string normalized = value.Trim().ToUpperInvariant();
        byte[] hash = HMACSHA256.HashData(blindIndexKey, Encoding.UTF8.GetBytes(normalized));
        string index = Convert.ToHexString(hash);

        return index;
    }
}
