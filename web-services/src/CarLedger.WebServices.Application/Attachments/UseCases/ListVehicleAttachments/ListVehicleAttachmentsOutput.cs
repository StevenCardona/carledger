using CarLedger.WebServices.Application.Attachments.Models;

namespace CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;

public sealed class ListVehicleAttachmentsOutput
{
    public required IReadOnlyList<AttachmentItem> Items { get; init; }
}
