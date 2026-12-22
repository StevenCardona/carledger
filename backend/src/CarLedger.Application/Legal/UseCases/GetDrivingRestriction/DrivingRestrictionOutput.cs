namespace CarLedger.Application.Legal.UseCases.GetDrivingRestriction;

/// <summary>
/// Pico y placa today. HasRule false: there is no verified rule in force for the vehicle's city, so no warning is shown (normativa §7).
/// </summary>
public record DrivingRestrictionOutput(DateOnly Date, bool HasRule, bool IsRestricted);
