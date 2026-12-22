namespace CarLedger.Application.Movements;

/// <summary>
/// What a history line is. The numbers are stored in the SQL union, so they never change.
/// </summary>
public enum HistoryItemKind
{
    FuelLog = 0,
    Expense = 1,
    Income = 2,
    QuotaEntry = 3,
    Maintenance = 4
}
