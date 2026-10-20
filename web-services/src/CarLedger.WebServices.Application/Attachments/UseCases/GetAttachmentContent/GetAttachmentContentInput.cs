namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;

public sealed class GetAttachmentContentInput
{
    public Guid AttachmentId { get; set; }

    public required string Token { get; set; }
}
