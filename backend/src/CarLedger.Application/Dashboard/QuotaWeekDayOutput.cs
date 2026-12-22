namespace CarLedger.Application.Dashboard;

/// <summary>
/// One day of the week of a daily quota.
/// </summary>
public record QuotaWeekDayOutput(DateOnly Date, QuotaWeekDayState State);
