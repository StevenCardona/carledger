using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>AWS S3 (or S3-compatible) object storage adapter.</summary>
public sealed class AwsS3ObjectStorage : IObjectStorage, IDisposable
{
    private readonly IAmazonS3 _client;
    private readonly string _bucket;

    public AwsS3ObjectStorage(IOptions<StorageOptions> options)
    {
        var aws = options.Value.Aws;
        if (string.IsNullOrWhiteSpace(aws.Bucket))
        {
            throw new InvalidOperationException(
                "Storage:Aws:Bucket is required when Storage:Provider is aws.");
        }

        if (string.IsNullOrWhiteSpace(aws.AccessKey) || string.IsNullOrWhiteSpace(aws.SecretKey))
        {
            throw new InvalidOperationException(
                "Storage:Aws:AccessKey and SecretKey are required when Storage:Provider is aws.");
        }

        _bucket = aws.Bucket;
        var credentials = new BasicAWSCredentials(aws.AccessKey, aws.SecretKey);
        var config = new AmazonS3Config();
        if (!string.IsNullOrWhiteSpace(aws.ServiceUrl))
        {
            config.ServiceURL = aws.ServiceUrl;
            config.ForcePathStyle = aws.ForcePathStyle;
        }
        else if (!string.IsNullOrWhiteSpace(aws.Region))
        {
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(aws.Region);
        }

        _client = new AmazonS3Client(credentials, config);
    }

    public async Task PutAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = storageKey,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };
        await _client.PutObjectAsync(request, cancellationToken);
    }

    public async Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        try
        {
            await _client.DeleteObjectAsync(_bucket, storageKey, cancellationToken);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // MVP: missing object is fine for soft-delete of metadata.
        }
    }

    public Task<string> CreateReadUrlAsync(
        ObjectReadUrlRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var urlRequest = new GetPreSignedUrlRequest
        {
            BucketName = _bucket,
            Key = request.StorageKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.Add(request.Ttl)
        };
        return Task.FromResult(_client.GetPreSignedURL(urlRequest));
    }

    public async Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.GetObjectAsync(_bucket, storageKey, cancellationToken);
            return response.ResponseStream;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public void Dispose() => _client.Dispose();
}
