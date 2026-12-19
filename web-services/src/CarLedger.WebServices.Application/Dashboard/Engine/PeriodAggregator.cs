using CarLedger.WebServices.Application.Dashboard.Models;
using CarLedger.WebServices.Application.Vehicles;

namespace CarLedger.WebServices.Application.Dashboard.Engine;

/// <summary>Scope-level numbers of design §6.6 (display mode, totals, comparison, monthly average).</summary>
public sealed class PeriodAggregate
{
    public const string WorkMode = "work";
    public const string WithIncomeMode = "withIncome";
    public const string PersonalMode = "personal";

    public required string DisplayMode { get; init; }

    public required IReadOnlyList<VehiclePeriodResult> Vehicles { get; init; }

    public decimal Expenses { get; init; }

    public decimal Incomes { get; init; }

    public decimal? Result { get; init; }

    public string? ResultKind { get; init; }

    public int KmTotal { get; init; }

    public decimal? CostPerKm { get; init; }
}

public static class PeriodAggregator
{
    public static PeriodAggregate Aggregate(IReadOnlyList<VehiclePeriodResult> vehicles)
    {
        var expenses = Round2(vehicles.Sum(vehicle => vehicle.Expenses));
        var incomes = Round2(vehicles.Sum(vehicle => vehicle.Incomes));

        var mode = vehicles.Any(vehicle => vehicle.Use == "work")
            ? PeriodAggregate.WorkMode
            : incomes > 0
                ? PeriodAggregate.WithIncomeMode
                : PeriodAggregate.PersonalMode;

        decimal? result = null;
        string? kind = null;
        if (mode == PeriodAggregate.WorkMode)
        {
            result = Round2(incomes - expenses);
            kind = "profit";
        }
        else if (mode == PeriodAggregate.WithIncomeMode)
        {
            result = Round2(expenses - incomes);
            kind = "netCost";
        }

        // Cost per km only over the vehicles that have km (design §6.6).
        var withKm = vehicles.Where(vehicle => vehicle.Km > 0).ToArray();
        var kmTotal = vehicles.Sum(vehicle => vehicle.Km);
        var kmWithReadings = withKm.Sum(vehicle => vehicle.Km);
        decimal? costPerKm = kmWithReadings > 0
            ? Math.Round(withKm.Sum(vehicle => vehicle.Expenses) / kmWithReadings, 0, MidpointRounding.AwayFromZero)
            : null;

        return new PeriodAggregate
        {
            DisplayMode = mode,
            Vehicles = vehicles,
            Expenses = expenses,
            Incomes = incomes,
            Result = result,
            ResultKind = kind,
            KmTotal = kmTotal,
            CostPerKm = costPerKm
        };
    }

    public static PeriodAggregate ComputeScope(
        PeriodDataSet dataSet,
        IReadOnlyList<Guid> vehicleIds,
        DateOnly from,
        DateOnly to) =>
        Aggregate(vehicleIds.Select(id => dataSet.Compute(id, from, to)).ToArray());

    /// <summary>Comparison with the previous period; available only when there is history that old.</summary>
    public static ComparisonItem Compare(
        PeriodDataSet dataSet,
        IReadOnlyList<Guid> vehicleIds,
        PeriodAggregate current,
        PeriodRange period)
    {
        var previous = period.Previous();
        var oldest = dataSet.OldestMovementDate(vehicleIds);
        if (oldest is null || oldest > previous.From)
        {
            return new ComparisonItem { Available = false, PreviousLabel = previous.Label };
        }

        var before = ComputeScope(dataSet, vehicleIds, previous.From, previous.To);
        decimal? resultDelta = current.ResultKind switch
        {
            "profit" => Round2(ResultFor(current, "profit") - ResultFor(before, "profit")),
            "netCost" => Round2(ResultFor(current, "netCost") - ResultFor(before, "netCost")),
            _ => null
        };

        return new ComparisonItem
        {
            Available = true,
            PreviousLabel = previous.Label,
            ExpensesDelta = Round2(current.Expenses - before.Expenses),
            IncomesDelta = Round2(current.Incomes - before.Incomes),
            ResultDelta = resultDelta
        };
    }

    /// <summary>
    /// Month view: average of the last 3 complete calendar months with expenses before the period.
    /// Year view: year total divided by the months elapsed. Null when there is nothing to average.
    /// </summary>
    public static decimal? MonthlyAverage(
        PeriodDataSet dataSet,
        IReadOnlyList<Guid> vehicleIds,
        PeriodRange period,
        decimal periodExpenses)
    {
        if (!period.IsMonth)
        {
            var today = ColombiaCalendar.Today();
            var monthsElapsed = period.Year < today.Year
                ? 12
                : period.Year == today.Year
                    ? today.Month
                    : 0;
            return monthsElapsed > 0 && periodExpenses > 0
                ? Math.Round(periodExpenses / monthsElapsed, 0, MidpointRounding.AwayFromZero)
                : null;
        }

        var totals = new List<decimal>();
        var cursor = period.From;
        for (var step = 0; step < 24 && totals.Count < 3; step++)
        {
            cursor = cursor.AddMonths(-1);
            var monthEnd = cursor.AddMonths(1).AddDays(-1);
            var total = dataSet.ExpensesBetween(vehicleIds, cursor, monthEnd);
            if (total > 0)
            {
                totals.Add(total);
            }
        }

        return totals.Count == 0
            ? null
            : Math.Round(totals.Average(), 0, MidpointRounding.AwayFromZero);
    }

    private static decimal ResultFor(PeriodAggregate aggregate, string kind) =>
        kind == "profit"
            ? aggregate.Incomes - aggregate.Expenses
            : aggregate.Expenses - aggregate.Incomes;

    private static decimal Round2(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
