namespace CarLedger.Application.Movements;

/// <summary>
/// The columns the history pages on in SQL, from fuel logs, expenses, incomes and quota exceptions together
/// (UNION ALL). Kind is a <see cref="HistoryItemKind"/> number.
/// </summary>
public class HistoryKey
{
    public Guid Id { get; set; }

    public int Kind { get; set; }

    public DateOnly Date { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
