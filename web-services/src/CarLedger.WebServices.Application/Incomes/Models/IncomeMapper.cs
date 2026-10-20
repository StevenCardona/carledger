using CarLedger.WebServices.Domain.Entities.Incomes;

namespace CarLedger.WebServices.Application.Incomes.Models;

internal static class IncomeMapper
{
    public static IncomeItem ToItem(Income income) =>
        new()
        {
            Id = income.Id,
            VehicleId = income.VehicleId,
            ActivityId = income.ActivityId,
            Amount = income.Amount.Amount,
            Currency = income.Amount.Currency,
            Date = income.EventDate,
            Period = income.Period,
            Description = income.Description,
            Odometer = income.Odometer
        };
}
