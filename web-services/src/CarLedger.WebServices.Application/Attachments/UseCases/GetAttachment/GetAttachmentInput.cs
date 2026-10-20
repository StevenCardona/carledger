namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;

public sealed class GetAttachmentInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid AttachmentId { get; set; }
}
