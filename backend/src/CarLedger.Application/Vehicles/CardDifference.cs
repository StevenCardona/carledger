namespace CarLedger.Application.Vehicles;

/// <summary>
/// A field where the form says something else than the card. Both values are shown to the user.
/// </summary>
public record CardDifference(string Field, string CardValue, string FormValue);
