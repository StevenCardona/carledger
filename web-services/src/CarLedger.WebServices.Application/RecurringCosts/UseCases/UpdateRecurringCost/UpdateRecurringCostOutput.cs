using CarLedger.WebServices.Application.RecurringCosts.Models;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;

public sealed class UpdateRecurringCostOutput
{
    public required RecurringCostItem RecurringCost { get; init; }
}
