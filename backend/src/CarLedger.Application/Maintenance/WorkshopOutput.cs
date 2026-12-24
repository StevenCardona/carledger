namespace CarLedger.Application.Maintenance;

/// <summary>
/// A workshop of the account, for the autocomplete.
/// </summary>
public record WorkshopOutput(Guid Id, string Name, string? City);
