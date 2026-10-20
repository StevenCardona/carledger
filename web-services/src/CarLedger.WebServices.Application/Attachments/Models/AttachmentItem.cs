namespace CarLedger.WebServices.Application.Attachments.Models;

public sealed class AttachmentItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string Type { get; init; }

    public required string ContentType { get; init; }

    public required long SizeBytes { get; init; }

    public required string Url { get; init; }

    public string? RelatedEntityType { get; init; }

    public Guid? RelatedEntityId { get; init; }
}
