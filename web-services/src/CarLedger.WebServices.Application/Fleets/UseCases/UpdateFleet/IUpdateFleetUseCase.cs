using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;

public interface IUpdateFleetUseCase
{
    Task<Result<UpdateFleetOutput>> ExecuteAsync(
        UpdateFleetInput input,
        CancellationToken cancellationToken);
}
