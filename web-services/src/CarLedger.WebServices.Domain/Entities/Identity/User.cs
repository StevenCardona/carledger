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

    /// <summary>
    /// True when residence city and Ley 1581 consent are present.
    /// Used by onboarding gates and (later) domain-route filters.
    /// </summary>
    public bool IsProfileComplete() =>
        CityId.HasValue && DataConsentGranted && DataConsentGrantedAt.HasValue;
}
