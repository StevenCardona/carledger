namespace CarLedger.Application.Movements;

/// <summary>
/// What went out and came in during a month of the page, with the same filter ("Entró · Salió", wireframe 06):
/// fuel logs, expenses and quotas the user pays as spent; incomes and quotas paid to the user as received. Quotas
/// count what was really paid (assumed-paid quotas, partial payments and payments of debt).
/// </summary>
public record HistoryMonthOutput(int Year, int Month, decimal Spent, decimal Received);
