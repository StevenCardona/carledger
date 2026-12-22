using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;

namespace CarLedger.Application.Dashboard.UseCases.GetDashboardTrend;

/// <summary>
/// Income and expenses per month for the last months (the current one included), for all active vehicles or one.
/// </summary>
public class GetDashboardTrendUseCase(
    DashboardVehicleReader vehicleReader,
    FixedQuotaReader quotaReader,
    VehicleMoneyReader moneyReader)
{
    public const int DefaultMonths = 6;

    public async Task<Result<IReadOnlyList<TrendMonthOutput>>> ExecuteAsync(
        Guid actorId,
        int? months,
        Guid? vehicleId,
        CancellationToken cancellationToken)
    {
        int count = months ?? DefaultMonths;
        bool isValidCount = count is >= 1 and <= MonthPeriod.MaxTrendMonths;
        if (!isValidCount)
        {
            return Result<IReadOnlyList<TrendMonthOutput>>.Failure(DashboardErrors.InvalidMonths());
        }

        List<DashboardVehicle> active = await vehicleReader.ReadAsync(actorId, vehicleId, cancellationToken);
        if (vehicleId is not null && active.Count == 0)
        {
            return Result<IReadOnlyList<TrendMonthOutput>>.Failure(VehicleErrors.NotFound());
        }

        List<Guid> vehicleIds = active.Select(vehicle => vehicle.Id).ToList();
        MonthPeriod current = MonthPeriod.Current();
        MonthPeriod first = current.Plus(-(count - 1));
        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => vehicleIds.Contains(quota.VehicleId)),
            cancellationToken);
        List<VehicleMoney> money = await moneyReader.ReadAsync(vehicleIds, first.Start, current.End, quotas, cancellationToken);

        List<TrendMonthOutput> trend = [];
        for (int index = 0; index < count; index++)
        {
            MonthPeriod month = first.Plus(index);
            List<VehicleMoney> inMonth = MoneyTotals.InMonth(money, month).ToList();
            trend.Add(new TrendMonthOutput(month.Year, month.Month, MoneyTotals.Received(inMonth), MoneyTotals.Spent(inMonth)));
        }

        return Result<IReadOnlyList<TrendMonthOutput>>.Success(trend);
    }
}
