namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// The month's result by use. LeftOver is "lo que te queda" (received − spent); Amount is the figure shown with the
/// word (always positive): the profit, the loss or the net cost.
/// </summary>
public record MonthlyResult(MonthlyResultKind Kind, decimal LeftOver, decimal Amount);
