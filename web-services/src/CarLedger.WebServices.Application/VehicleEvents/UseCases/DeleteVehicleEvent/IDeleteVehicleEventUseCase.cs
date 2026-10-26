using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.DeleteVehicleEvent;

public interface IDeleteVehicleEventUseCase
{
    Task<Result<DeleteVehicleEventOutput>> ExecuteAsync(
        DeleteVehicleEventInput input,
        CancellationToken cancellationToken);
}