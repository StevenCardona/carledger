namespace CarLedger.Application.Movements;

/// <summary>
/// Quota figures of a person who pays the user (D-35): delivered in the month (amount, and quotas paid in full of
/// the quotas due), what they owe today and for which days, delivered in the year up to that month, and their quotas.
/// </summary>
public record PersonQuotaSummaryOutput(
    Guid PersonId,
    int Year,
    int Month,
    decimal DeliveredAmount,
    int QuotasDue,
    int QuotasMet,
    decimal OwesAmount,
    IReadOnlyList<DateOnly> OwedDates,
    decimal DeliveredThisYear,
    IReadOnlyList<FixedQuotaOutput> Quotas);
