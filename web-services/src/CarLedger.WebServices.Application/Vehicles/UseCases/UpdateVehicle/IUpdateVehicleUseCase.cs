using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;

public interface IUpdateVehicleUseCase
{
    Task<Result<UpdateVehicleOutput>> ExecuteAsync(
        UpdateVehicleInput input,
        CancellationToken cancellationToken);
}
