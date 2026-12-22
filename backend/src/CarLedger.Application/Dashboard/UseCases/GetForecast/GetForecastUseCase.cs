using CarLedger.Application.Legal;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Time;
using CarLedger.Models.Movements;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Dashboard.UseCases.GetForecast;

/// <summary>
/// What the user has to pay in the next days (Dashboard:ForecastDays): documents due by then (overdue ones too) with
/// the last paid amount or the rule's estimate, and the due dates of the active quotas the user pays.
/// </summary>
public class GetForecastUseCase(
    DashboardVehicleReader vehicleReader,
    VehicleObligationsReader obligationsReader,
    FixedQuotaReader quotaReader,
    IOptions<DashboardSettings> settings)
{
    public async Task<ForecastOutput> ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        DateOnly to = today.AddDays(settings.Value.ForecastDays);
        List<DashboardVehicle> active = await vehicleReader.ReadAsync(actorId, null, cancellationToken);
        Dictionary<Guid, string> plates = active.ToDictionary(vehicle => vehicle.Id, vehicle => vehicle.Plate);
        List<Guid> vehicleIds = plates.Keys.ToList();

        List<ForecastItemOutput> items = [];
        Dictionary<Guid, VehicleObligations> obligations = await obligationsReader.ReadManyAsync(actorId, vehicleIds, today, cancellationToken);
        foreach (VehicleObligations vehicleObligations in obligations.Values)
        {
            foreach (VehicleObligation item in vehicleObligations.Items)
            {
                bool isPayable = ObligationExpenseConcept.CodeFor(item.Rule.Obligation) is not null;
                bool isDue = item.NextDueDate is not null && item.NextDueDate <= to;
                if (!isPayable || !isDue)
                {
                    continue;
                }

                items.Add(new ForecastItemOutput(
                    ForecastItemKind.Obligation,
                    item.NextDueDate!.Value,
                    AmountOf(item),
                    vehicleObligations.VehicleId,
                    plates[vehicleObligations.VehicleId],
                    item.Rule.Obligation,
                    null,
                    null));
            }
        }

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => vehicleIds.Contains(quota.VehicleId)
                && quota.Direction == QuotaDirection.Outgoing
                && quota.Status == QuotaStatus.Active),
            cancellationToken);
        foreach (FixedQuotaWithStanding quota in quotas)
        {
            FixedQuotaOutput summary = FixedQuotaReader.ToOutput(quota);
            if (summary.Status != QuotaStatus.Active || summary.IsComplete)
            {
                continue;
            }

            List<DateOnly> dueDates = CalculateQuotaDueDates.Until(FixedQuotaReader.PlanOf(quota.Quota), to)
                .Where(date => date >= today && (quota.Quota.EndDate is null || date <= quota.Quota.EndDate))
                .ToList();
            if (quota.Quota.TotalQuotas is not null)
            {
                int left = Math.Max(quota.Quota.TotalQuotas.Value - summary.QuotasCounted, 0);
                dueDates = dueDates.Take(left).ToList();
            }

            items.AddRange(dueDates.Select(date => new ForecastItemOutput(
                ForecastItemKind.Quota,
                date,
                summary.CurrentAmount,
                quota.Quota.VehicleId,
                summary.Plate,
                null,
                quota.Quota.Id,
                summary.CounterpartyName ?? summary.PersonName)));
        }

        List<ForecastItemOutput> ordered = items.OrderBy(item => item.Date).ThenBy(item => item.Plate).ToList();
        decimal total = ordered.Sum(item => item.Amount ?? 0);
        bool hasUnknownAmounts = ordered.Any(item => item.Amount is null);
        ForecastOutput output = new(today, to, total, hasUnknownAmounts, ordered);

        return output;
    }

    /// <summary>
    /// The last paid amount, or the rule's annual estimate for one period.
    /// </summary>
    private static decimal? AmountOf(VehicleObligation item)
    {
        if (item.Record?.LastPaidAmount is not null)
        {
            return item.Record.LastPaidAmount;
        }

        decimal? annual = item.Rule.Effect.AnnualAmount;
        if (annual is null)
        {
            return null;
        }

        int periodMonths = item.Rule.Effect.PeriodMonths ?? 12;
        decimal amount = decimal.Round(annual.Value * periodMonths / 12, 0);

        return amount;
    }
}
