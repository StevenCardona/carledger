namespace CarLedger.WebServices.WebApi.Identity;

/// <summary>Clerk subject claims used for domain user JIT and profile updates.</summary>
public sealed record ClerkIdentity(
    string ClerkUserId,
    string? Email,
    string? DisplayName);
