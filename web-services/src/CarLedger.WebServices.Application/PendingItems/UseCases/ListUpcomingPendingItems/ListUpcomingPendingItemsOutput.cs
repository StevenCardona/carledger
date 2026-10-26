using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;

public sealed class ListUpcomingPendingItemsOutput
{
    public required IReadOnlyList<PendingItemItem> Items { get; init; }
}
