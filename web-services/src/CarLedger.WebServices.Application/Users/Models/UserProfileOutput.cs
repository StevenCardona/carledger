namespace CarLedger.WebServices.Application.Users.Models;

/// <summary>Public profile payload for GET/PUT /users/me.</summary>
public sealed class UserProfileOutput
{
    public required Guid Id { get; init; }

    public required string ClerkUserId { get; init; }

    public string? DisplayName { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    public required string CountryCode { get; init; }

    public Guid? CityId { get; init; }

    public bool DataConsentGranted { get; init; }

    public DateTimeOffset? DataConsentGrantedAt { get; init; }

    public string? ConsentVersion { get; init; }

    public DateTimeOffset? ConsentAggregateAt { get; init; }

    public required bool ProfileComplete { get; init; }
}
