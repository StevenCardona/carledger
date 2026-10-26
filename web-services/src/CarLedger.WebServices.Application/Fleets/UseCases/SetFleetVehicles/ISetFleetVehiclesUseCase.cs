using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;

public interface ISetFleetVehiclesUseCase
{
    Task<Result<SetFleetVehiclesOutput>> ExecuteAsync(
        SetFleetVehiclesInput input,
        CancellationToken cancellationToken);
}
