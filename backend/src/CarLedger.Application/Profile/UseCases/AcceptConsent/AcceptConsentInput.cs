namespace CarLedger.Application.Profile.UseCases.AcceptConsent;

/// <summary>
/// The version of the consent text the user accepted; it must be the current one.
/// </summary>
public record AcceptConsentInput(string? Version);
