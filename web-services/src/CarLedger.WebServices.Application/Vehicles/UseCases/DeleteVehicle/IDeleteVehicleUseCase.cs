using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public interface IDeleteVehicleUseCase
{
    Task<Result<DeleteVehicleOutput>> ExecuteAsync(
        DeleteVehicleInput input,
        CancellationToken cancellationToken);
}
