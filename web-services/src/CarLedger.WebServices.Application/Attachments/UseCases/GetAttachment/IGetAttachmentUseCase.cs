using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;

public interface IGetAttachmentUseCase
{
    Task<Result<GetAttachmentOutput>> ExecuteAsync(
        GetAttachmentInput input,
        CancellationToken cancellationToken);
}
