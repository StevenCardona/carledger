using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;

public sealed class UpdatePendingItemOutput
{
    public required PendingItemItem PendingItem { get; init; }
}
