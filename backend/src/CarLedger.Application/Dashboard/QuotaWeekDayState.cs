namespace CarLedger.Application.Dashboard;

/// <summary>
/// How a day of the week went for a daily quota ("Entregas de esta semana").
/// </summary>
public enum QuotaWeekDayState
{
    Paid,
    PartlyPaid,
    NotPaid,
    NotCharged,
    Paused,
    ToCome,
    NoQuota
}
