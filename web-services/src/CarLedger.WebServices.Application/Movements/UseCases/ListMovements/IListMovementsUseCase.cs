using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Movements.UseCases.ListMovements;

public interface IListMovementsUseCase
{
    Task<Result<ListMovementsOutput>> ExecuteAsync(
        ListMovementsInput input,
        CancellationToken cancellationToken);
}