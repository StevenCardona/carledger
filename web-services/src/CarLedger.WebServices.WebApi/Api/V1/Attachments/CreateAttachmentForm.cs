namespace CarLedger.WebServices.WebApi.Api.V1.Attachments;

/// <summary>Multipart form for POST /attachments.</summary>
public sealed class CreateAttachmentForm
{
    public IFormFile? File { get; set; }

    public Guid VehicleId { get; set; }

    public string? Type { get; set; }

    public string? RelatedEntityType { get; set; }

    public Guid? RelatedEntityId { get; set; }
}
