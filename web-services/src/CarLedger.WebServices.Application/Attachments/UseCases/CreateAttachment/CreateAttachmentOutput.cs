using CarLedger.WebServices.Application.Attachments.Models;

namespace CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;

public sealed class CreateAttachmentOutput
{
    public required AttachmentItem Attachment { get; init; }
}
