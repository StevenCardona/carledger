namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>
/// Metadata for a stored file (S3 key); binary is not in PostgreSQL.
/// </summary>
public sealed class Attachment : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public string AttachmentType { get; set; } = string.Empty;

    public string StorageKey { get; set; } = string.Empty;

    public string? ContentType { get; set; }

    public long? SizeBytes { get; set; }

    public string? RelatedEntityType { get; set; }

    public Guid? RelatedEntityId { get; set; }
}

