namespace CarLedger.Application.Movements;

/// <summary>
/// The driver (or client) a movement is tied to.
/// </summary>
public record MovementPerson(Guid Id, string FullName);
