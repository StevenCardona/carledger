namespace CarLedger.Application.Shared.Paging;

/// <summary>
/// One page of a list, paged in SQL. <see cref="Total"/> counts every row that matches the filters.
/// </summary>
public record PagedOutput<TItem>(
    IReadOnlyList<TItem> Items,
    int Page,
    int PageSize,
    int Total);
