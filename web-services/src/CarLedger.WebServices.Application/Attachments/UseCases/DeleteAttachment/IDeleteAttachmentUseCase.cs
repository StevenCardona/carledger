using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Attachments.UseCases.DeleteAttachment;

public interface IDeleteAttachmentUseCase
{
    Task<Result<DeleteAttachmentOutput>> ExecuteAsync(
        DeleteAttachmentInput input,
        CancellationToken cancellationToken);
}
