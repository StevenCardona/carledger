using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;

public interface IGetAttachmentContentUseCase
{
    Task<Result<GetAttachmentContentOutput>> ExecuteAsync(
        GetAttachmentContentInput input,
        CancellationToken cancellationToken);
}
