using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;

public interface IListUpcomingPendingItemsUseCase
{
    Task<Result<ListUpcomingPendingItemsOutput>> ExecuteAsync(
        ListUpcomingPendingItemsInput input,
        CancellationToken cancellationToken);
}
