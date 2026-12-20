namespace CarLedger.Application.Vehicles.UseCases.AddOdometerReading;

/// <summary>
/// A manual reading ("¿Cuántos km tiene hoy?"). <see cref="ReadingDate"/> defaults to today. A reading lower than the
/// last one is refused unless <see cref="IsCorrection"/> is true (the dashboard was changed) and a <see cref="Reason"/> is given.
/// </summary>
public record AddOdometerReadingInput(
    int? Km,
    DateOnly? ReadingDate,
    bool IsCorrection,
    string? Reason);
