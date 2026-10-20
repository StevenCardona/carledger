namespace CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;

public sealed class CreateAttachmentInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }

    public required string Type { get; set; }

    public string? RelatedEntityType { get; set; }

    public Guid? RelatedEntityId { get; set; }

    public required string ContentType { get; set; }

    public long SizeBytes { get; set; }

    /// <summary>Caller owns disposal after ExecuteAsync returns.</summary>
    public required Stream Content { get; set; }
}
