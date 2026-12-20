namespace CarLedger.Application.Profile.UseCases.ConfirmIdCard;

/// <summary>
/// The fields as the user checked and, if needed, corrected them.
/// </summary>
public record ConfirmIdCardInput(string? DocumentNumber, string? LastNames, string? FirstNames, string? BirthDate);
