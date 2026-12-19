using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;

public interface ICreatePolicyUseCase
{
    Task<Result<CreatePolicyOutput>> ExecuteAsync(
        CreatePolicyInput input,
        CancellationToken cancellationToken);
}