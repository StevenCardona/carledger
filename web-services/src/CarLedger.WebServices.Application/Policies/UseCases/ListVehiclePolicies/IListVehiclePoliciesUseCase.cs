using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;

public interface IListVehiclePoliciesUseCase
{
    Task<Result<ListVehiclePoliciesOutput>> ExecuteAsync(
        ListVehiclePoliciesInput input,
        CancellationToken cancellationToken);
}