using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;

public interface IListVehiclePendingItemsUseCase
{
    Task<Result<ListVehiclePendingItemsOutput>> ExecuteAsync(
        ListVehiclePendingItemsInput input,
        CancellationToken cancellationToken);
}
