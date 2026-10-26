using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;

public sealed class ListVehiclePendingItemsOutput
{
    public required IReadOnlyList<PendingItemItem> Items { get; init; }
}
