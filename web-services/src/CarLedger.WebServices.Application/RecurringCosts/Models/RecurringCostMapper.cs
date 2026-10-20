using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.RecurringCosts.Models;

internal static class RecurringCostMapper
{
    public static RecurringCostItem ToItem(RecurringCost cost) =>
        new()
        {
            Id = cost.Id,
            VehicleId = cost.VehicleId,
            Category = cost.Category,
            EstimatedAmount = cost.EstimatedAmount.Amount,
            Currency = cost.EstimatedAmount.Currency,
            DueDate = cost.DueDate,
            Frequency = cost.Frequency
        };
}
