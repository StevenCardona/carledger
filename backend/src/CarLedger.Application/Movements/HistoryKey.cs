namespace CarLedger.Application.Movements;

/// <summary>
/// The columns the history pages on in SQL, from fuel logs and expenses together (UNION ALL).
/// </summary>
public class HistoryKey
{
    public Guid Id { get; set; }

    public bool IsFuelLog { get; set; }

    public DateOnly Date { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
