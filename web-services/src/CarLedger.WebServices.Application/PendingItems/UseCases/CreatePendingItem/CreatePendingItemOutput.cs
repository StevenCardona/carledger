using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CreatePendingItem;

public sealed class CreatePendingItemOutput
{
    public required PendingItemItem PendingItem { get; init; }
}
