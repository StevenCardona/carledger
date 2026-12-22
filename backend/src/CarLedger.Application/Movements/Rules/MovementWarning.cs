namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// A soft warning (KB §14): the movement is saved only after the user confirms it.
/// </summary>
public record MovementWarning(string Code, string Detail);
