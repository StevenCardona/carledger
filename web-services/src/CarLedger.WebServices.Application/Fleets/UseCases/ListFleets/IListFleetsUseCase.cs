using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Fleets.UseCases.ListFleets;

public interface IListFleetsUseCase
{
    Task<Result<ListFleetsOutput>> ExecuteAsync(
        ListFleetsInput input,
        CancellationToken cancellationToken);
}
