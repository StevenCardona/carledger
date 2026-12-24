namespace CarLedger.Application.Shared.Alerts;

/// <summary>
/// Vencido / Por vencer / Al día (KB §11): "Por vencer" when the due date falls within the user's alert lead days.
/// </summary>
public static class CalculateObligationStatus
{
    public static ObligationStatus Calculate(DateOnly? nextDueDate, DateOnly today, int alertLeadDays)
    {
        if (nextDueDate is null)
        {
            return ObligationStatus.NoData;
        }

        if (nextDueDate < today)
        {
            return ObligationStatus.Overdue;
        }

        DateOnly lastDayOfWarning = today.AddDays(alertLeadDays);
        if (nextDueDate <= lastDayOfWarning)
        {
            return ObligationStatus.DueSoon;
        }

        return ObligationStatus.UpToDate;
    }
}
