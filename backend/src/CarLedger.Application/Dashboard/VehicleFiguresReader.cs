using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The figures of the vehicle cards of one month (D-35), for the vehicles of one page of the list.
/// </summary>
public class VehicleFiguresReader(
    FixedQuotaReader quotaReader,
    VehicleMoneyReader moneyReader,
    FuelEfficiencyReader efficiencyReader,
    UpcomingReader upcomingReader)
{
    public async Task<Dictionary<Guid, VehicleFiguresOutput>> ReadAsync(
        Guid actorId,
        IReadOnlyDictionary<Guid, Modality?> vehicleModalities,
        MonthPeriod month,
        CancellationToken cancellationToken)
    {
        List<Guid> vehicleIds = vehicleModalities.Keys.ToList();
        Dictionary<Guid, VehicleFiguresOutput> figures = [];
        if (vehicleIds.Count == 0)
        {
            return figures;
        }

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => vehicleIds.Contains(quota.VehicleId)),
            cancellationToken);
        List<VehicleMoney> money = await moneyReader.ReadAsync(vehicleIds, month.Start, month.End, quotas, cancellationToken);
        Dictionary<Guid, decimal> efficiency = await efficiencyReader.LatestAsync(vehicleIds, cancellationToken);
        List<UpcomingItemOutput> upcoming = await upcomingReader.ReadAsync(actorId, cancellationToken);

        foreach (Guid vehicleId in vehicleIds)
        {
            List<VehicleMoney> own = money.Where(item => item.VehicleId == vehicleId).ToList();
            decimal spent = MoneyTotals.Spent(own);
            decimal received = MoneyTotals.Received(own);
            Modality? modality = vehicleModalities[vehicleId];
            VehicleUse use = modality is null ? VehicleUse.Personal : CalculateMonthlyResult.UseOf(modality.Value);
            UpcomingItemOutput? mostUrgent = upcoming.FirstOrDefault(item => item.VehicleId == vehicleId
                && item.Status is ObligationStatus.Overdue or ObligationStatus.DueSoon);
            figures[vehicleId] = new VehicleFiguresOutput(
                spent,
                received,
                CalculateMonthlyResult.For(use, received, spent),
                efficiency.TryGetValue(vehicleId, out decimal kmPerUnit) ? kmPerUnit : null,
                mostUrgent);
        }

        return figures;
    }
}
