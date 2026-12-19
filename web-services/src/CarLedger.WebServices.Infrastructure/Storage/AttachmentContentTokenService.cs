using System.Security.Cryptography;
using System.Text;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>HMAC-based short-lived tokens for the local content endpoint.</summary>
public sealed class AttachmentContentTokenService(IOptions<StorageOptions> options)
    : IAttachmentContentTokenService
{
    public string CreateToken(Guid attachmentId, TimeSpan ttl)
    {
        var expiresAtUnix = DateTimeOffset.UtcNow.Add(ttl).ToUnixTimeSeconds();
        var payload = $"{attachmentId:D}.{expiresAtUnix}";
        var signature = Sign(payload);
        return $"{payload}.{signature}";
    }

    public bool TryValidate(string token, Guid attachmentId)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var parts = token.Split('.', 3);
        if (parts.Length != 3)
        {
            return false;
        }

        if (!Guid.TryParse(parts[0], out var tokenAttachmentId) || tokenAttachmentId != attachmentId)
        {
            return false;
        }

        if (!long.TryParse(parts[1], out var expiresAtUnix))
        {
            return false;
        }

        if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() > expiresAtUnix)
        {
            return false;
        }

        var payload = $"{parts[0]}.{parts[1]}";
        byte[] expected;
        byte[] actual;
        try
        {
            expected = Convert.FromHexString(Sign(payload));
            actual = Convert.FromHexString(parts[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        if (expected.Length == 0 || expected.Length != actual.Length)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private string Sign(string payload)
    {
        var key = options.Value.Local.TokenSigningKey;
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException(
                "Storage:Local:TokenSigningKey is required when using the local storage provider.");
        }

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
