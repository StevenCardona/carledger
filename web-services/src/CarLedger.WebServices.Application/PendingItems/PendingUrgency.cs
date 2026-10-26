using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;

namespace CarLedger.WebServices.Application.PendingItems;

/// <summary>Urgency rules of design UX-05 (worst of date and km wins).</summary>
internal static class PendingUrgency
{
    public readonly record struct Evaluation(string Urgency, int? RemainingDays, int? RemainingKm);

    public static Evaluation Evaluate(PendingItem item, DateOnly today, int currentOdometer)
    {
        if (item.Status == PendingItemStatuses.Done)
        {
            return new Evaluation(PendingUrgencies.Ok, null, null);
        }

        int? remainingDays = item.DueDate is { } dueDate
            ? dueDate.DayNumber - today.DayNumber
            : null;
        int? remainingKm = item.DueOdometerKm is { } dueKm
            ? dueKm - currentOdometer
            : null;

        if (remainingDays is < 0 || remainingKm is < 0)
        {
            return new Evaluation(PendingUrgencies.Overdue, remainingDays, remainingKm);
        }

        if (remainingDays is { } days && days <= item.NotifyDaysBefore
            || remainingKm is { } km && km <= item.NotifyKmBefore)
        {
            return new Evaluation(PendingUrgencies.DueSoon, remainingDays, remainingKm);
        }

        return new Evaluation(PendingUrgencies.Ok, remainingDays, remainingKm);
    }

    public static int Rank(string urgency) =>
        urgency switch
        {
            PendingUrgencies.Overdue => 0,
            PendingUrgencies.DueSoon => 1,
            _ => 2
        };

    /// <summary>Closeness used after urgency: days when present, otherwise km at roughly 50 km/day.</summary>
    public static long Closeness(int? remainingDays, int? remainingKm)
    {
        if (remainingDays is { } days)
        {
            return days;
        }

        return remainingKm is { } km ? km / 50 : long.MaxValue;
    }
}
