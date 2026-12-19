using CarLedger.WebServices.Domain.Entities.Expenses;

namespace CarLedger.WebServices.Application.FuelLogs.Models;

internal static class FuelLogMapper
{
    public static FuelLogItem ToItem(FuelLog log, Expense expense) =>
        new()
        {
            Id = log.Id,
            VehicleId = log.VehicleId,
            ExpenseId = log.ExpenseId,
            Date = log.EventDate,
            Odometer = log.Odometer,
            Gallons = log.Gallons,
            PricePerGallon = log.PricePerGallon.Amount,
            Amount = expense.Amount.Amount,
            Currency = expense.Amount.Currency,
            IsFullTank = log.IsFullTank,
            FuelType = log.FuelType,
            StationProviderId = log.StationProviderId
        };
}
