using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;

public interface IGetVehicleUseCase
{
    Task<Result<GetVehicleOutput>> ExecuteAsync(
        GetVehicleInput input,
        CancellationToken cancellationToken);
}
