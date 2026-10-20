namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;

public sealed class GetAttachmentContentOutput
{
    public required Stream Content { get; init; }

    public required string ContentType { get; init; }

    public required string FileName { get; init; }
}
