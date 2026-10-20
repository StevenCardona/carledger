using System.Security.Claims;

namespace CarLedger.WebServices.WebApi.Identity;

/// <inheritdoc />
public sealed class ClerkIdentityResolver : IClerkIdentityResolver
{
    /// <inheritdoc />
    public ClerkIdentity? Resolve(ClaimsPrincipal principal)
    {
        var clerkUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");
        if (string.IsNullOrWhiteSpace(clerkUserId))
        {
            return null;
        }

        var email = principal.FindFirstValue(ClaimTypes.Email)
            ?? principal.FindFirstValue("email");

        var displayName = principal.FindFirstValue("name")
            ?? BuildDisplayName(
                principal.FindFirstValue(ClaimTypes.GivenName)
                    ?? principal.FindFirstValue("given_name"),
                principal.FindFirstValue(ClaimTypes.Surname)
                    ?? principal.FindFirstValue("family_name"));

        return new ClerkIdentity(clerkUserId, email, displayName);
    }

    private static string? BuildDisplayName(string? givenName, string? familyName)
    {
        var parts = new[] { givenName, familyName }
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(part => part!.Trim())
            .ToArray();
        return parts.Length == 0 ? null : string.Join(' ', parts);
    }
}
