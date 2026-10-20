using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>Azure Blob Storage object storage adapter.</summary>
public sealed class AzureBlobObjectStorage : IObjectStorage
{
    private readonly BlobContainerClient _container;

    public AzureBlobObjectStorage(IOptions<StorageOptions> options)
    {
        var azure = options.Value.Azure;
        if (string.IsNullOrWhiteSpace(azure.ConnectionString))
        {
            throw new InvalidOperationException(
                "Storage:Azure:ConnectionString is required when Storage:Provider is azure.");
        }

        if (string.IsNullOrWhiteSpace(azure.Container))
        {
            throw new InvalidOperationException(
                "Storage:Azure:Container is required when Storage:Provider is azure.");
        }

        var service = new BlobServiceClient(azure.ConnectionString);
        _container = service.GetBlobContainerClient(azure.Container);
        _container.CreateIfNotExists(PublicAccessType.None);
    }

    public async Task PutAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var blob = _container.GetBlobClient(storageKey);
        await blob.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            },
            cancellationToken);
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var blob = _container.GetBlobClient(storageKey);
        await blob.DeleteIfExistsAsync(cancellationToken: cancellationToken);
    }

    public Task<string> CreateReadUrlAsync(
        ObjectReadUrlRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var blob = _container.GetBlobClient(request.StorageKey);
        if (!blob.CanGenerateSasUri)
        {
            throw new InvalidOperationException(
                "Azure storage credentials cannot generate SAS URLs. Use an account key connection string.");
        }

        var sas = new BlobSasBuilder
        {
            BlobContainerName = _container.Name,
            BlobName = request.StorageKey,
            Resource = "b",
            ExpiresOn = DateTimeOffset.UtcNow.Add(request.Ttl)
        };
        sas.SetPermissions(BlobSasPermissions.Read);
        return Task.FromResult(blob.GenerateSasUri(sas).ToString());
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        var blob = _container.GetBlobClient(storageKey);
        try
        {
            var response = await blob.DownloadStreamingAsync(cancellationToken: cancellationToken);
            return response.Value.Content;
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            return null;
        }
    }
}
