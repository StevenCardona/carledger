using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Users.UseCases.ProcessClerkWebhook;

public interface IProcessClerkWebhookUseCase
{
    Task<Result<ProcessClerkWebhookOutput>> ExecuteAsync(
        ProcessClerkWebhookInput input,
        CancellationToken cancellationToken);
}
