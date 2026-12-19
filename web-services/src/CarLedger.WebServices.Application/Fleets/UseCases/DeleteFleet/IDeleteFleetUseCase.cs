using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Fleets.UseCases.DeleteFleet;

public interface IDeleteFleetUseCase
{
    Task<Result<DeleteFleetOutput>> ExecuteAsync(
        DeleteFleetInput input,
        CancellationToken cancellationToken);
}
