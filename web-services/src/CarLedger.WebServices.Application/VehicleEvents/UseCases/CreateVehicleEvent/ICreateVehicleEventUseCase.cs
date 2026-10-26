using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;

public interface ICreateVehicleEventUseCase
{
    Task<Result<CreateVehicleEventOutput>> ExecuteAsync(
        CreateVehicleEventInput input,
        CancellationToken cancellationToken);
}