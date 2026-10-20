namespace CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;

public sealed class ListVehicleAttachmentsInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
}
