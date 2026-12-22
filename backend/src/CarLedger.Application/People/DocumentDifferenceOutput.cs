namespace CarLedger.Application.People;

/// <summary>
/// A field where the document says something different from what the user typed. It never blocks (KB §5.3).
/// </summary>
public record DocumentDifferenceOutput(string Field, string? TypedValue, string? ReadValue);
