namespace CarLedger.Application.Movements;

/// <summary>
/// One line of the history: a fuel log or an expense, with the full movement in its own field.
/// </summary>
public record HistoryItemOutput(
    HistoryItemKind Kind,
    Guid Id,
    DateOnly Date,
    decimal Amount,
    FuelLogOutput? FuelLog,
    ExpenseOutput? Expense);
