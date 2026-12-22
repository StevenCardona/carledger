namespace CarLedger.Application.Movements;

/// <summary>
/// What went out and came in during a month of the page, with the same filter ("Entró · Salió", wireframe 06).
/// Received stays 0 until incomes (BC-10).
/// </summary>
public record HistoryMonthOutput(int Year, int Month, decimal Spent, decimal Received);
