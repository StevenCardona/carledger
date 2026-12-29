using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;

namespace CarLedger.Application.Dashboard.UseCases.GetDashboardSummary;

/// <summary>
/// What came in, went out and is left in a month for all active vehicles, the result by use, who owes the user and
/// what the user owes, the comparison with the previous month, the ranking of vehicles and the spend by category.
/// </summary>
public class GetDashboardSummaryUseCase(
    DashboardVehicleReader vehicleReader,
    FixedQuotaReader quotaReader,
    VehicleMoneyReader moneyReader,
    IReadOnlyRepository<ExpenseCategory> categories)
{
    public async Task<Result<DashboardSummaryOutput>> ExecuteAsync(Guid actorId, string? month, CancellationToken cancellationToken)
    {
        MonthPeriod? period = MonthPeriod.Parse(month);
        if (period is null)
        {
            return Result<DashboardSummaryOutput>.Failure(DashboardErrors.InvalidMonth());
        }

        List<DashboardVehicle> active = await vehicleReader.ReadAsync(actorId, null, cancellationToken);
        List<Guid> vehicleIds = active.Select(vehicle => vehicle.Id).ToList();
        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => vehicleIds.Contains(quota.VehicleId)),
            cancellationToken);
        List<VehicleMoney> money = await moneyReader.ReadAsync(vehicleIds, period.Previous().Start, period.End, quotas, cancellationToken);
        List<VehicleMoney> monthMoney = MoneyTotals.InMonth(money, period).ToList();

        List<VehicleResultOutput> perVehicle = active
            .Select(vehicle =>
            {
                List<VehicleMoney> own = monthMoney.Where(item => item.VehicleId == vehicle.Id).ToList();
                decimal vehicleReceived = MoneyTotals.Received(own);
                decimal vehicleSpent = MoneyTotals.Spent(own);

                return new VehicleResultOutput(
                    vehicle.Id,
                    vehicle.Plate,
                    vehicle.MunicipalityName,
                    vehicle.Service,
                    vehicle.MakeName,
                    vehicle.LineName,
                    vehicle.CoverPhotoId,
                    vehicle.Use,
                    vehicleReceived,
                    vehicleSpent,
                    vehicleReceived - vehicleSpent,
                    CalculateMonthlyResult.For(vehicle.Use, vehicleReceived, vehicleSpent));
            })
            .OrderByDescending(vehicle => vehicle.LeftOver)
            .ThenBy(vehicle => vehicle.Plate)
            .ToList();

        decimal received = MoneyTotals.Received(monthMoney);
        decimal spent = MoneyTotals.Spent(monthMoney);
        VehicleUse accountUse = active.Any(vehicle => vehicle.Use == VehicleUse.Business) ? VehicleUse.Business : VehicleUse.Personal;
        MonthlyResult result = CalculateMonthlyResult.For(accountUse, received, spent);

        List<FixedQuotaWithStanding> incomingWithDebt = quotas
            .Where(quota => quota.Quota.Direction == QuotaDirection.Incoming && quota.Standing.Balance > 0 && quota.Quota.PersonId is not null)
            .ToList();
        decimal owedToYou = incomingWithDebt.Sum(quota => quota.Standing.Balance);
        DebtorOutput? mainDebtor = incomingWithDebt
            .GroupBy(quota => quota.Quota.PersonId!.Value)
            .Select(group => new DebtorOutput(group.Key, group.First().Quota.Person?.FullName ?? string.Empty, group.Sum(quota => quota.Standing.Balance)))
            .OrderByDescending(debtor => debtor.Amount)
            .FirstOrDefault();
        decimal youOwe = quotas
            .Where(quota => quota.Quota.Direction == QuotaDirection.Outgoing)
            .Sum(quota => quota.Standing.Balance);

        PreviousMonthOutput? previous = active.Count == 0
            ? null
            : PreviousMonth.Compare(period, active.Min(vehicle => vehicle.AddedOn), money, received, spent);
        List<CategoryAmountOutput> byCategory = await CategoryAmounts.ByCategoryAsync(categories, monthMoney, cancellationToken);

        DashboardSummaryOutput output = new(
            period.Year,
            period.Month,
            received,
            spent,
            received - spent,
            result,
            owedToYou,
            mainDebtor,
            youOwe,
            previous,
            perVehicle,
            byCategory);

        return Result<DashboardSummaryOutput>.Success(output);
    }
}
