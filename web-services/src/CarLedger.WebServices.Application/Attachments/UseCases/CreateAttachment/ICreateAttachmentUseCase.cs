using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;

public interface ICreateAttachmentUseCase
{
    Task<Result<CreateAttachmentOutput>> ExecuteAsync(
        CreateAttachmentInput input,
        CancellationToken cancellationToken);
}
