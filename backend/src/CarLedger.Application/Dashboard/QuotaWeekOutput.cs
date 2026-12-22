namespace CarLedger.Application.Dashboard;

/// <summary>
/// This week (Monday to Sunday, Bogotá) of the incoming daily quotas.
/// </summary>
public record QuotaWeekOutput(DateOnly WeekStart, DateOnly WeekEnd, IReadOnlyList<QuotaWeekRowOutput> Quotas);
