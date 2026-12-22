using CarLedger.Application.Shared.Alerts;

namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The next maintenance of a plan item (KB §8.2): last done + interval, in km and/or months; the estimated date is
/// today + km left ÷ km per day (rounded down); whichever comes first counts.
/// Overdue: no km left or the date passed. Due soon: the date within the alert days, or 10 % of the km interval or
/// less left. No data: no interval, or nothing known about the last one.
/// </summary>
public static class CalculateMaintenanceDue
{
    public const decimal DueSoonShareOfInterval = 0.10m;

    public static MaintenanceDue For(MaintenanceDueInput input)
    {
        bool hasInterval = input.IntervalKm is not null || input.IntervalMonths is not null;
        if (!hasInterval)
        {
            return new MaintenanceDue(null, null, null, null, null, ObligationStatus.NoData);
        }

        bool isKnown = input.LastDate is not null || input.LastKm is not null;
        DateOnly baseDate = input.LastDate ?? input.Today;
        int? baseKm = input.LastKm ?? input.CurrentKm;

        int? dueKm = null;
        int? remainingKm = null;
        if (input.IntervalKm is not null && baseKm is not null)
        {
            dueKm = baseKm.Value + input.IntervalKm.Value;
            int currentKm = input.CurrentKm ?? baseKm.Value;
            remainingKm = dueKm.Value - currentKm;
        }

        DateOnly? dueDate = null;
        if (input.IntervalMonths is not null)
        {
            dueDate = baseDate.AddMonths(input.IntervalMonths.Value);
        }

        DateOnly? estimatedDate = null;
        bool canEstimate = remainingKm is not null && input.KmPerDay is > 0;
        if (canEstimate)
        {
            int daysLeft = (int)Math.Floor(Math.Max(remainingKm!.Value, 0) / input.KmPerDay!.Value);
            estimatedDate = input.Today.AddDays(daysLeft);
        }

        DateOnly? nextDate = Earlier(dueDate, estimatedDate);
        ObligationStatus status = StatusOf(input, isKnown, remainingKm, dueDate, nextDate);
        MaintenanceDue due = new(dueKm, remainingKm, dueDate, estimatedDate, nextDate, status);

        return due;
    }

    private static ObligationStatus StatusOf(
        MaintenanceDueInput input,
        bool isKnown,
        int? remainingKm,
        DateOnly? dueDate,
        DateOnly? nextDate)
    {
        bool isOverdue = remainingKm is <= 0 || dueDate < input.Today;
        if (isOverdue)
        {
            return ObligationStatus.Overdue;
        }

        if (!isKnown)
        {
            return ObligationStatus.NoData;
        }

        bool isDateSoon = nextDate is not null && nextDate.Value <= input.Today.AddDays(input.AlertLeadDays);
        bool isKmSoon = remainingKm is not null
            && input.IntervalKm is not null
            && remainingKm.Value <= input.IntervalKm.Value * DueSoonShareOfInterval;
        if (isDateSoon || isKmSoon)
        {
            return ObligationStatus.DueSoon;
        }

        return ObligationStatus.UpToDate;
    }

    private static DateOnly? Earlier(DateOnly? first, DateOnly? second)
    {
        if (first is null)
        {
            return second;
        }

        if (second is null)
        {
            return first;
        }

        DateOnly earlier = first.Value <= second.Value ? first.Value : second.Value;

        return earlier;
    }
}
