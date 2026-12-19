using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.UpdateVehicleEvent;

public interface IUpdateVehicleEventUseCase
{
    Task<Result<UpdateVehicleEventOutput>> ExecuteAsync(
        UpdateVehicleEventInput input,
        CancellationToken cancellationToken);
}