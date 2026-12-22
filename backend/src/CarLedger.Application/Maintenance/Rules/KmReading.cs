namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// One odometer reading used to measure how much a vehicle is driven.
/// </summary>
public record KmReading(DateOnly Date, int Km);
