namespace CarLedger.WebServices.Domain.Entities.Identity;

/// <summary>
/// Domain user profile linked to a Clerk identity via ClerkUserId.
/// </summary>
public sealed class User : AuditableEntity
{
    public string ClerkUserId { get; set; } = string.Empty;

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string CountryCode { get; set; } = "CO";

    public Guid? CityId { get; set; }

    public City? City { get; set; }

    public bool DataConsentGranted { get; set; }

    public DateTimeOffset? DataConsentGrantedAt { get; set; }

    /// <summary>Privacy policy / C1 document version accepted at onboarding (F1-07).</summary>
    public string? ConsentVersion { get; set; }

    /// <summary>
    /// When set, the user opted into anonymous aggregates (C2) for comparatives (F1-07).
    /// </summary>
    public DateTimeOffset? ConsentAggregateAt { get; set; }

    /// <summary>
    /// True when residence city and Ley 1581 consent (C1) are present.
    /// C2 (<see cref="ConsentAggregateAt"/>) is optional and does not gate the profile.
    /// </summary>
    public bool IsProfileComplete() =>
        CityId.HasValue && DataConsentGranted && DataConsentGrantedAt.HasValue;
}
