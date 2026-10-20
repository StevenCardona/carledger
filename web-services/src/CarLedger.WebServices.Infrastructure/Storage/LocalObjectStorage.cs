using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>Disk-backed object storage under a configured root folder.</summary>
public sealed class LocalObjectStorage(
    IOptions<StorageOptions> options,
    IAttachmentContentTokenService contentTokenService) : IObjectStorage
{
    public async Task PutAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var path = ResolvePath(storageKey);
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var file = new FileStream(
            path,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = ResolvePath(storageKey);
        if (File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }

    public Task<string> CreateReadUrlAsync(
        ObjectReadUrlRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var token = contentTokenService.CreateToken(request.AttachmentId, request.Ttl);
        var baseUrl = options.Value.Local.ContentBaseUrl.TrimEnd('/');
        var url = $"{baseUrl}/api/v1/attachments/{request.AttachmentId:D}/content?token={Uri.EscapeDataString(token)}";
        return Task.FromResult(url);
    }

    public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = ResolvePath(storageKey);
        if (!File.Exists(path))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Task.FromResult<Stream?>(stream);
    }

    private string ResolvePath(string storageKey)
    {
        var root = Path.GetFullPath(options.Value.Local.Root);
        var relative = storageKey.Replace('/', Path.DirectorySeparatorChar);
        var full = Path.GetFullPath(Path.Combine(root, relative));
        if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Storage key resolves outside the configured root.");
        }

        return full;
    }
}
