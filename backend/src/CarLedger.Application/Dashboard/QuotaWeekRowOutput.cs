namespace CarLedger.Application.Dashboard;

/// <summary>
/// One person's daily quota this week: each day, what they delivered and what they still owe for the week.
/// </summary>
public record QuotaWeekRowOutput(
    Guid FixedQuotaId,
    Guid? PersonId,
    string? PersonName,
    Guid VehicleId,
    string Plate,
    decimal Amount,
    IReadOnlyList<QuotaWeekDayOutput> Days,
    decimal PaidThisWeek,
    decimal OwedThisWeek);
