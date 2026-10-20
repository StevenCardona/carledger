using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public interface ICreateVehicleUseCase
{
    Task<Result<CreateVehicleOutput>> ExecuteAsync(
        CreateVehicleInput input,
        CancellationToken cancellationToken);
}
