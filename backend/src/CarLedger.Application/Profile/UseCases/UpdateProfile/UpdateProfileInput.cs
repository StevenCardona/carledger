namespace CarLedger.Application.Profile.UseCases.UpdateProfile;

/// <summary>
/// <see cref="AlertLeadDays"/> is how many days before a due date something becomes "Por vencer": 5, 10, 15 or 20.
/// </summary>
public record UpdateProfileInput(string? FullName, int AlertLeadDays);
