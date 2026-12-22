namespace CarLedger.Application.Dashboard;

/// <summary>
/// One month of the income and expenses chart.
/// </summary>
public record TrendMonthOutput(int Year, int Month, decimal Received, decimal Spent);
