namespace CarLedger.WebServices.Domain.Ports;

/// <summary>Parameters for minting a short-lived read URL for an attachment object.</summary>
public sealed class ObjectReadUrlRequest
{
    public required string StorageKey { get; init; }

    public required Guid AttachmentId { get; init; }

    public required TimeSpan Ttl { get; init; }
}
