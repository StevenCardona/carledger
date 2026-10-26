using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;

public interface ICreateFleetUseCase
{
    Task<Result<CreateFleetOutput>> ExecuteAsync(
        CreateFleetInput input,
        CancellationToken cancellationToken);
}
