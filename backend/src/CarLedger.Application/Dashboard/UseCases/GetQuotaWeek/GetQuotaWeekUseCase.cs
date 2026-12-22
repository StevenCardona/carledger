using CarLedger.Application.Movements;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Time;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard.UseCases.GetQuotaWeek;

/// <summary>
/// "Entregas de esta semana": for each incoming daily quota of an active vehicle, each day of this week paid, not paid,
/// not charged, paused, still to come or with no quota.
/// </summary>
public class GetQuotaWeekUseCase(FixedQuotaReader quotaReader)
{
    public async Task<QuotaWeekOutput> ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
        DateOnly weekStart = today.AddDays(-daysSinceMonday);
        DateOnly weekEnd = weekStart.AddDays(6);

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => quota.Direction == QuotaDirection.Incoming
                && quota.Frequency == QuotaFrequency.Daily
                && quota.Vehicle!.Status == VehicleStatus.Active
                && quota.StartDate <= weekEnd
                && (quota.EndDate == null || quota.EndDate >= weekStart)),
            cancellationToken);

        List<QuotaWeekRowOutput> rows = [];
        foreach (FixedQuotaWithStanding quota in quotas)
        {
            FixedQuotaOutput summary = FixedQuotaReader.ToOutput(quota);
            QuotaPlan plan = FixedQuotaReader.PlanOf(quota.Quota);
            List<QuotaWeekDayOutput> days = [];
            for (DateOnly day = weekStart; day <= weekEnd; day = day.AddDays(1))
            {
                days.Add(new QuotaWeekDayOutput(day, StateOf(plan, quota.Standing, day, today)));
            }

            List<QuotaPeriod> weekPeriods = quota.Standing.Periods
                .Where(period => period.DueDate >= weekStart && period.DueDate <= weekEnd)
                .ToList();
            rows.Add(new QuotaWeekRowOutput(
                quota.Quota.Id,
                quota.Quota.PersonId,
                summary.PersonName,
                quota.Quota.VehicleId,
                summary.Plate,
                summary.CurrentAmount,
                days,
                weekPeriods.Sum(period => period.Paid),
                weekPeriods.Sum(period => period.Owed)));
        }

        List<QuotaWeekRowOutput> ordered = rows.OrderBy(row => row.PersonName).ThenBy(row => row.Plate).ToList();
        QuotaWeekOutput output = new(weekStart, weekEnd, ordered);

        return output;
    }

    private static QuotaWeekDayState StateOf(QuotaPlan plan, QuotaStanding standing, DateOnly day, DateOnly today)
    {
        bool isInPlan = day >= plan.StartDate
            && (plan.EndDate is null || day <= plan.EndDate)
            && plan.ApplicableDays.HasFlag(CalculateQuotaDueDates.DayFlag(day));
        if (!isInPlan)
        {
            return QuotaWeekDayState.NoQuota;
        }

        if (day > today)
        {
            return QuotaWeekDayState.ToCome;
        }

        QuotaPeriod? period = standing.Periods.FirstOrDefault(candidate => candidate.DueDate == day);
        if (period is null)
        {
            return QuotaWeekDayState.NoQuota;
        }

        QuotaWeekDayState state = period.State switch
        {
            QuotaPeriodState.Paid => QuotaWeekDayState.Paid,
            QuotaPeriodState.PartlyPaid => QuotaWeekDayState.PartlyPaid,
            QuotaPeriodState.NotPaid => QuotaWeekDayState.NotPaid,
            QuotaPeriodState.NotApplicable => QuotaWeekDayState.NotCharged,
            _ => QuotaWeekDayState.Paused
        };

        return state;
    }
}
