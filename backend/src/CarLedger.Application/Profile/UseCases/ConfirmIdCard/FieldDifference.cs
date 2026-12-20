namespace CarLedger.Application.Profile.UseCases.ConfirmIdCard;

/// <summary>
/// A field the user changed after the AI read it.
/// </summary>
public record FieldDifference(string? Read, string? Confirmed);
