using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;

public interface ICompletePendingItemUseCase
{
    Task<Result<CompletePendingItemOutput>> ExecuteAsync(
        CompletePendingItemInput input,
        CancellationToken cancellationToken);
}
