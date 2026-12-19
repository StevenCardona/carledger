using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;

public interface IGetVehicleAnnualCostUseCase
{
    Task<Result<GetVehicleAnnualCostOutput>> ExecuteAsync(
        GetVehicleAnnualCostInput input,
        CancellationToken cancellationToken);
}
