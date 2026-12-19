using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;

public interface ICreateMaintenancePlanUseCase
{
    Task<Result<CreateMaintenancePlanOutput>> ExecuteAsync(
        CreateMaintenancePlanInput input,
        CancellationToken cancellationToken);
}
