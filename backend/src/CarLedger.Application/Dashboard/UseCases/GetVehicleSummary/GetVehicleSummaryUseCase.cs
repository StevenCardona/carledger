using CarLedger.Application.Dashboard.Rules;
using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard.UseCases.GetVehicleSummary;

/// <summary>
/// The Resumen tab of a vehicle for one month.
/// </summary>
public class GetVehicleSummaryUseCase(
    DashboardVehicleReader vehicleReader,
    FixedQuotaReader quotaReader,
    VehicleMoneyReader moneyReader,
    FuelEfficiencyReader efficiencyReader,
    VehicleObligationsReader obligationsReader,
    UpcomingReader upcomingReader,
    IReadOnlyRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<ExpenseCategory> categories)
{
    public const int OwnershipMonths = 12;

    public async Task<Result<VehicleSummaryOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, string? month, CancellationToken cancellationToken)
    {
        MonthPeriod? period = MonthPeriod.Parse(month);
        if (period is null)
        {
            return Result<VehicleSummaryOutput>.Failure(DashboardErrors.InvalidMonth());
        }

        DashboardVehicle? vehicle = (await vehicleReader.ReadAsync(actorId, vehicleId, cancellationToken)).FirstOrDefault();
        if (vehicle is null)
        {
            return Result<VehicleSummaryOutput>.Failure(VehicleErrors.NotFound());
        }

        DateOnly today = BogotaClock.Today();
        MonthPeriod current = MonthPeriod.Current();
        MonthPeriod earliest = period.Previous().Start < current.Plus(-OwnershipMonths).Start ? period.Previous() : current.Plus(-OwnershipMonths);
        DateOnly from = earliest.Start;
        DateOnly to = period.End > current.End ? period.End : current.End;

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => quota.VehicleId == vehicleId),
            cancellationToken);
        List<VehicleMoney> money = await moneyReader.ReadAsync([vehicleId], from, to, quotas, cancellationToken);
        List<VehicleMoney> monthMoney = MoneyTotals.InMonth(money, period).ToList();
        decimal received = MoneyTotals.Received(monthMoney);
        decimal spent = MoneyTotals.Spent(monthMoney);

        List<KmReading> readings = await odometerReadings.Query()
            .Where(reading => reading.VehicleId == vehicleId)
            .Select(reading => new KmReading(reading.ReadingDate, reading.Km))
            .ToListAsync(cancellationToken);
        int? monthKm = CalculatePeriodKm.For(readings, period.Start, period.End);
        decimal? costPerKm = monthKm is > 0 ? CalculateCostPerKm.For(spent, monthKm.Value) : null;

        VehicleObligations obligations = (await obligationsReader.ReadAsync(actorId, vehicleId, today, cancellationToken))!;
        List<LegalCostItem> costItems = obligations.Items
            .Select(item => new LegalCostItem(item.Rule, item.Record?.LastPaidOn, item.Record?.LastPaidAmount))
            .ToList();
        decimal? legalMonthlyCost = CalculateLegalMonthlyCost.Calculate(costItems, today);
        IEnumerable<VehicleMoney> lastTwelveMonths = money.Where(item => new DateOnly(item.Year, item.Month, 1) >= current.Plus(-OwnershipMonths).Start
            && new DateOnly(item.Year, item.Month, 1) < current.Start);
        decimal? ownership = CalculateMonthlyCosts.Ownership(legalMonthlyCost, lastTwelveMonths);
        IEnumerable<MonthPeriod> completeMonths = Enumerable.Range(1, OwnershipMonths).Select(back => current.Plus(-back));
        decimal? usage = CalculateMonthlyCosts.Usage(money, completeMonths);

        Dictionary<Guid, decimal> efficiency = await efficiencyReader.LatestAsync([vehicleId], cancellationToken);
        List<UpcomingItemOutput> upcoming = (await upcomingReader.ReadAsync(actorId, cancellationToken))
            .Where(item => item.VehicleId == vehicleId && item.Status is ObligationStatus.Overdue or ObligationStatus.DueSoon)
            .ToList();
        List<CategoryAmountOutput> byCategory = await CategoryAmounts.ByCategoryAsync(categories, monthMoney, cancellationToken);

        VehicleSummaryOutput output = new(
            vehicleId,
            period.Year,
            period.Month,
            received,
            spent,
            received - spent,
            CalculateMonthlyResult.For(vehicle.Use, received, spent),
            PreviousMonth.Compare(period, vehicle.AddedOn, money, received, spent),
            efficiency.TryGetValue(vehicleId, out decimal kmPerUnit) ? kmPerUnit : null,
            monthKm,
            costPerKm,
            ownership,
            usage,
            byCategory,
            upcoming);

        return Result<VehicleSummaryOutput>.Success(output);
    }
}
