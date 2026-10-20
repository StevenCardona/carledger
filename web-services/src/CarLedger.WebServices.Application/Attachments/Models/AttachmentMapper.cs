using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.Attachments.Models;

public static class AttachmentMapper
{
    public static AttachmentItem ToItem(Attachment attachment, string url) =>
        new()
        {
            Id = attachment.Id,
            VehicleId = attachment.VehicleId,
            Type = attachment.AttachmentType,
            ContentType = attachment.ContentType ?? "application/octet-stream",
            SizeBytes = attachment.SizeBytes ?? 0,
            Url = url,
            RelatedEntityType = attachment.RelatedEntityType,
            RelatedEntityId = attachment.RelatedEntityId
        };
}
