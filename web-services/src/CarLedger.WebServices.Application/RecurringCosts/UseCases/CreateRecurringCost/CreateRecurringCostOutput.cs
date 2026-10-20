using CarLedger.WebServices.Application.RecurringCosts.Models;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;

public sealed class CreateRecurringCostOutput
{
    public required RecurringCostItem RecurringCost { get; init; }
}
