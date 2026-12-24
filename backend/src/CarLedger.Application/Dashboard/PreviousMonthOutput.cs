namespace CarLedger.Application.Dashboard;

/// <summary>
/// The previous month and the difference in pesos with the shown month (never in percent, KB §10).
/// </summary>
public record PreviousMonthOutput(
    decimal Received,
    decimal Spent,
    decimal LeftOver,
    decimal ReceivedDifference,
    decimal SpentDifference,
    decimal LeftOverDifference);
