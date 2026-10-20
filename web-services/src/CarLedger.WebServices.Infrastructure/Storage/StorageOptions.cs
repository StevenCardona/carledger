namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>Object storage provider selection and credentials.</summary>
public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>One of: local, azure, aws.</summary>
    public string Provider { get; set; } = StorageProviders.Local;

    public int PresignMinutes { get; set; } = 15;

    public LocalStorageOptions Local { get; set; } = new();

    public AzureStorageOptions Azure { get; set; } = new();

    public AwsStorageOptions Aws { get; set; } = new();
}

public static class StorageProviders
{
    public const string Local = "local";
    public const string Azure = "azure";
    public const string Aws = "aws";
}

public sealed class LocalStorageOptions
{
    public string Root { get; set; } = @"C:\car-ledger";

    /// <summary>Public base URL of this API used to build content links (e.g. http://localhost:5080).</summary>
    public string ContentBaseUrl { get; set; } = "http://localhost:5080";

    /// <summary>
    /// HMAC secret for content tokens. When empty, a development default is used (local provider only).
    /// </summary>
    public string TokenSigningKey { get; set; } = string.Empty;
}

public sealed class AzureStorageOptions
{
    public string ConnectionString { get; set; } = string.Empty;

    public string Container { get; set; } = string.Empty;
}

public sealed class AwsStorageOptions
{
    public string Bucket { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public string? ServiceUrl { get; set; }

    public bool ForcePathStyle { get; set; }
}
