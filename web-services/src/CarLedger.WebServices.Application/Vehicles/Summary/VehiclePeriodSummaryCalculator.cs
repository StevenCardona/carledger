using CarLedger.WebServices.Application.Dashboard.Engine;
using CarLedger.WebServices.Application.Dashboard.Models;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>Vehicle summaries built on the shared <see cref="IPeriodResultsEngine"/>.</summary>
public sealed class VehiclePeriodSummaryCalculator(
    IPeriodResultsEngine engine) : IVehiclePeriodSummaryCalculator
{
    public async Task<VehiclePeriodSummary> CalculateAsync(
        Guid vehicleId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        var dataSet = await engine.LoadAsync([vehicleId], to, cancellationToken);
        var result = dataSet.Compute(vehicleId, from, to);

        ComparisonItem? comparison = null;
        decimal? monthlyAverage = null;
        if (PeriodRange.TryDetect(from, to, out var period))
        {
            var scope = new[] { vehicleId };
            var aggregate = PeriodAggregator.Aggregate([result]);
            comparison = PeriodAggregator.Compare(dataSet, scope, aggregate, period);
            monthlyAverage = PeriodAggregator.MonthlyAverage(dataSet, scope, period, result.Expenses);
        }

        return ToSummary(result, from, to, comparison, monthlyAverage);
    }

    public async Task<IReadOnlyDictionary<Guid, VehiclePeriodSummary>> CalculateManyAsync(
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        if (vehicleIds.Count == 0)
        {
            return new Dictionary<Guid, VehiclePeriodSummary>();
        }

        var ids = vehicleIds.Distinct().ToArray();
        var dataSet = await engine.LoadAsync(ids, to, cancellationToken);
        return ids.ToDictionary(
            id => id,
            id => ToSummary(dataSet.Compute(id, from, to), from, to, null, null));
    }

    private static VehiclePeriodSummary ToSummary(
        VehiclePeriodResult result,
        DateOnly from,
        DateOnly to,
        ComparisonItem? comparison,
        decimal? monthlyAverage) =>
        new()
        {
            From = from,
            To = to,
            TotalExpenses = result.Expenses,
            TotalIncomes = result.Incomes,
            Profit = Math.Round(result.Incomes - result.Expenses, 2, MidpointRounding.AwayFromZero),
            Currency = Money.DefaultCurrency,
            KmDriven = result.Km,
            CostPerKm = result.CostPerKm,
            FuelConsumptionKmPerGallon = result.KmPerGallon,
            Use = result.Use,
            DisplayMode = result.Use == "work"
                ? PeriodAggregate.WorkMode
                : result.Incomes > 0 ? PeriodAggregate.WithIncomeMode : PeriodAggregate.PersonalMode,
            KmPerGallon = result.KmPerGallon,
            KmPerGallonSuspect = result.KmPerGallonSuspect,
            Result = result.Result,
            ResultKind = result.ResultKind,
            MonthlyAverage = monthlyAverage,
            Comparison = comparison
        };
}
