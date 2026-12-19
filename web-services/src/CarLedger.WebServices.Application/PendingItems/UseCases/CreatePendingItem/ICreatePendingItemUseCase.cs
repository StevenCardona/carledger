using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CreatePendingItem;

public interface ICreatePendingItemUseCase
{
    Task<Result<CreatePendingItemOutput>> ExecuteAsync(
        CreatePendingItemInput input,
        CancellationToken cancellationToken);
}
