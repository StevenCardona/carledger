using CarLedger.Database.Shared.Security;
using Microsoft.Extensions.Options;

namespace CarLedger.Infrastructure.Files;

/// <summary>
/// Keeps the document and receipt files on disk, encrypted with the app key, under random names. Nothing about the
/// owner or the kind of document is in the file name. The files are only served through authenticated endpoints.
/// </summary>
public class FileStorage
{
    private readonly DataProtector protector;
    private readonly string rootPath;

    public FileStorage(DataProtector protector, IOptions<FileStorageSettings> settings, string contentRootPath)
    {
        this.protector = protector;
        rootPath = Path.GetFullPath(settings.Value.RootPath, contentRootPath);
        Directory.CreateDirectory(rootPath);
    }

    /// <summary>
    /// Encrypts and stores the file. Returns its key (the random name), to keep in the database.
    /// </summary>
    public async Task<string> SaveAsync(byte[] content, CancellationToken cancellationToken)
    {
        string fileKey = Guid.NewGuid().ToString("N");
        byte[] encrypted = protector.ProtectBytes(content);
        string filePath = GetFilePath(fileKey);

        await File.WriteAllBytesAsync(filePath, encrypted, cancellationToken);

        return fileKey;
    }

    /// <summary>
    /// Reads and decrypts a stored file. Returns null when it does not exist.
    /// </summary>
    public async Task<byte[]?> ReadAsync(string fileKey, CancellationToken cancellationToken)
    {
        string filePath = GetFilePath(fileKey);
        if (!File.Exists(filePath))
        {
            return null;
        }

        byte[] encrypted = await File.ReadAllBytesAsync(filePath, cancellationToken);
        byte[] content = protector.UnprotectBytes(encrypted);

        return content;
    }

    /// <summary>
    /// Removes a stored file. Nothing happens when it does not exist.
    /// </summary>
    public void Delete(string fileKey)
    {
        string filePath = GetFilePath(fileKey);

        File.Delete(filePath);
    }

    private string GetFilePath(string fileKey)
    {
        bool isValidKey = fileKey.Length == 32 && fileKey.All(char.IsAsciiHexDigitLower);
        if (!isValidKey)
        {
            throw new ArgumentException("Not a valid file key.", nameof(fileKey));
        }

        string filePath = Path.Combine(rootPath, fileKey + ".bin");

        return filePath;
    }
}
