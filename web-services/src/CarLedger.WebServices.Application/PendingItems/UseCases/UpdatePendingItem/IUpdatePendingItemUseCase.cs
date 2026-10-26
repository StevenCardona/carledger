using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;

public interface IUpdatePendingItemUseCase
{
    Task<Result<UpdatePendingItemOutput>> ExecuteAsync(
        UpdatePendingItemInput input,
        CancellationToken cancellationToken);
}
