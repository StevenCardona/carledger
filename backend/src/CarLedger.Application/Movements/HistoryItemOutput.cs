using CarLedger.Application.Maintenance;

namespace CarLedger.Application.Movements;

/// <summary>
/// One line of the history, with the full movement in the field of its kind. Assumed-paid quotas are not lines
/// (nothing was recorded); they count in the month totals.
/// </summary>
public record HistoryItemOutput(
    HistoryItemKind Kind,
    Guid Id,
    DateOnly Date,
    decimal Amount,
    FuelLogOutput? FuelLog,
    ExpenseOutput? Expense,
    IncomeOutput? Income,
    QuotaEntryHistoryOutput? QuotaEntry,
    MaintenanceRecordOutput? Maintenance);
