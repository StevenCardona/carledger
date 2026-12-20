using CarLedger.Models.Profile;

namespace CarLedger.Application.Profile;

/// <summary>
/// What the app knows about the signed-in user. Onboarding is complete when the name and the consent exist.
/// </summary>
public record ProfileOutput(
    string? FullName,
    string? Email,
    int AlertLeadDays,
    DateTimeOffset? ConsentAcceptedAt,
    string? ConsentVersion,
    bool HasIdCard,
    bool IsOnboardingComplete)
{
    public static ProfileOutput From(User user, bool hasIdCard)
    {
        bool hasName = !string.IsNullOrWhiteSpace(user.FullName);
        bool hasConsent = user.ConsentAcceptedAt is not null;

        ProfileOutput output = new(
            user.FullName,
            user.Email,
            user.AlertLeadDays,
            user.ConsentAcceptedAt,
            user.ConsentVersion,
            hasIdCard,
            hasName && hasConsent);

        return output;
    }
}
