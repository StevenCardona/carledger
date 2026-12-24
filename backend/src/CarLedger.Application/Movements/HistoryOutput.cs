namespace CarLedger.Application.Movements;

/// <summary>
/// A page of a vehicle's history, newest first, with the totals of the months it shows.
/// </summary>
public record HistoryOutput(
    IReadOnlyList<HistoryItemOutput> Items,
    int Page,
    int PageSize,
    int Total,
    IReadOnlyList<HistoryMonthOutput> Months);
