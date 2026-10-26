using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;

public sealed class AcceptMaintenanceSuggestionOutput
{
    public required PendingItemItem PendingItem { get; init; }
}
