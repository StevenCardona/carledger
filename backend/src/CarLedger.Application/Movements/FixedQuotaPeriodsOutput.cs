using CarLedger.Application.Movements.Rules;

namespace CarLedger.Application.Movements;

/// <summary>
/// A quota's history from–to: each due date with what was due, paid and owed, and the entries recorded
/// (exceptions, payments of debt, write-offs, amount changes, pauses).
/// </summary>
public record FixedQuotaPeriodsOutput(
    FixedQuotaOutput Quota,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<QuotaPeriod> Periods,
    IReadOnlyList<QuotaEventOutput> Events);
