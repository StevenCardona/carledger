using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>
/// DDS formulas: profit = incomes − expenses; costPerKm = expenses ÷ kmDriven;
/// fuelConsumptionKmPerGallon uses the last consecutive full-tank pair in the range
/// (km between those two fills ÷ gallons of the second fill).
/// </summary>
public sealed class VehiclePeriodSummaryCalculator(
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<Income> incomeReadRepository,
    IReadOnlyRepository<FuelLog> fuelLogReadRepository) : IVehiclePeriodSummaryCalculator
{
    private const int MoneyScale = 2;

    public async Task<VehiclePeriodSummary> CalculateAsync(
        Guid vehicleId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var expenses = await expenseReadRepository.ListAsync(
            expense =>
                expense.VehicleId == vehicleId
                && expense.EventDate >= from
                && expense.EventDate <= to,
            cancellationToken);

        var incomes = await incomeReadRepository.ListAsync(
            income =>
                income.VehicleId == vehicleId
                && income.EventDate >= from
                && income.EventDate <= to,
            cancellationToken);

        var fuelLogs = await fuelLogReadRepository.ListAsync(
            log =>
                log.VehicleId == vehicleId
                && log.EventDate >= from
                && log.EventDate <= to,
            cancellationToken);

        var totalExpenses = RoundMoney(expenses.Sum(expense => expense.Amount.Amount));
        var totalIncomes = RoundMoney(incomes.Sum(income => income.Amount.Amount));
        var profit = RoundMoney(totalIncomes - totalExpenses);

        var kmDriven = ComputeKmDriven(expenses, incomes);
        var costPerKm = kmDriven > 0
            ? RoundMoney(totalExpenses / kmDriven)
            : (decimal?)null;

        var fuelConsumption = ComputeFuelConsumption(fuelLogs);

        return new VehiclePeriodSummary
        {
            From = from,
            To = to,
            TotalExpenses = totalExpenses,
            TotalIncomes = totalIncomes,
            Profit = profit,
            Currency = Money.DefaultCurrency,
            KmDriven = kmDriven,
            CostPerKm = costPerKm,
            FuelConsumptionKmPerGallon = fuelConsumption
        };
    }

    /// <summary>
    /// Difference between max and min odometer among expenses and incomes that carry a reading.
    /// </summary>
    private static int ComputeKmDriven(
        IReadOnlyList<Expense> expenses,
        IReadOnlyList<Income> incomes)
    {
        var readings = new List<int>(expenses.Count + incomes.Count);
        readings.AddRange(expenses.Select(expense => expense.Odometer));
        foreach (var income in incomes)
        {
            if (income.Odometer is int odometer)
            {
                readings.Add(odometer);
            }
        }

        if (readings.Count < 2)
        {
            return 0;
        }

        var delta = readings.Max() - readings.Min();
        return delta > 0 ? delta : 0;
    }

    /// <summary>
    /// Window: full tanks in the period, ordered by date then odometer.
    /// Uses the last consecutive pair only; null when fewer than two full tanks,
    /// when km do not increase, or when the second fill has non-positive gallons.
    /// </summary>
    private static decimal? ComputeFuelConsumption(IReadOnlyList<FuelLog> fuelLogs)
    {
        var fullTanks = fuelLogs
            .Where(log => log.IsFullTank)
            .OrderBy(log => log.EventDate)
            .ThenBy(log => log.Odometer)
            .ToList();

        if (fullTanks.Count < 2)
        {
            return null;
        }

        var previous = fullTanks[^2];
        var current = fullTanks[^1];
        var km = current.Odometer - previous.Odometer;
        if (km <= 0 || current.Gallons <= 0)
        {
            return null;
        }

        return RoundMoney(km / current.Gallons);
    }

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, MoneyScale, MidpointRounding.AwayFromZero);
}
