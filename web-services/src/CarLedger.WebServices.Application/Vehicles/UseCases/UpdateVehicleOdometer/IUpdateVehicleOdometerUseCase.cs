using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;

public interface IUpdateVehicleOdometerUseCase
{
    Task<Result<UpdateVehicleOdometerOutput>> ExecuteAsync(
        UpdateVehicleOdometerInput input,
        CancellationToken cancellationToken);
}
