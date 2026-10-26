using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.DeletePendingItem;

public interface IDeletePendingItemUseCase
{
    Task<Result<DeletePendingItemOutput>> ExecuteAsync(
        DeletePendingItemInput input,
        CancellationToken cancellationToken);
}
