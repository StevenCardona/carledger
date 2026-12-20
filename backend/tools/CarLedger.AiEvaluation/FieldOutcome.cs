namespace CarLedger.AiEvaluation;

/// <summary>
/// The result of one measured field: matched or not, with the read value for the optional detail view.
/// </summary>
public sealed record FieldOutcome(bool IsCorrect, string? ReadValue, string? ExpectedValue);
