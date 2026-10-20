using CarLedger.WebServices.Application.Attachments.Models;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;

public sealed class GetAttachmentOutput
{
    public required AttachmentItem Attachment { get; init; }
}
