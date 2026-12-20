namespace CarLedger.Application.Profile;

/// <summary>
/// The current cédula with its data, and every confirmed one (the current included), newest first.
/// </summary>
public record IdCardHistoryOutput(IdCardOutput? Current, IReadOnlyList<IdCardVersionOutput> History);
