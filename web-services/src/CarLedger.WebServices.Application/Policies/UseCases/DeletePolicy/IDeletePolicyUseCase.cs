using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;

public interface IDeletePolicyUseCase
{
    Task<Result<DeletePolicyOutput>> ExecuteAsync(
        DeletePolicyInput input,
        CancellationToken cancellationToken);
}