using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Policies.UseCases.UpdatePolicy;

public interface IUpdatePolicyUseCase
{
    Task<Result<UpdatePolicyOutput>> ExecuteAsync(
        UpdatePolicyInput input,
        CancellationToken cancellationToken);
}