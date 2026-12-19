using CarLedger.WebServices.Application.MaintenancePlans.Models;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;

public sealed class ListMaintenanceSuggestionsOutput
{
    public required IReadOnlyList<MaintenanceSuggestionItem> Items { get; init; }
}
