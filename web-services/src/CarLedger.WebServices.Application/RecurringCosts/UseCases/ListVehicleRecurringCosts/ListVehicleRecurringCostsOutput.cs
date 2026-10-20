using CarLedger.WebServices.Application.RecurringCosts.Models;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;

public sealed class ListVehicleRecurringCostsOutput
{
    public required IReadOnlyList<RecurringCostItem> Items { get; init; }
}
