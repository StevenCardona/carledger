namespace CarLedger.WebApi.Shared.Auth;

/// <summary>
/// Settings of the <c>Clerk</c> section: the issuer of the session tokens and the frontend origins allowed to use them.
/// </summary>
public class ClerkSettings
{
    public const string SectionName = "Clerk";

    /// <summary>
    /// Frontend API URL of the Clerk instance (the token issuer), for example <c>https://xxx.clerk.accounts.dev</c>.
    /// </summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>
    /// Origins allowed in the <c>azp</c> claim of the token (where the user signed in).
    /// </summary>
    public List<string> AuthorizedParties { get; set; } = [];

    public void Validate()
    {
        bool hasAuthority = Uri.TryCreate(Authority, UriKind.Absolute, out Uri? authorityUri)
            && authorityUri.Scheme == Uri.UriSchemeHttps;
        if (!hasAuthority)
        {
            throw new InvalidOperationException("Clerk:Authority must be the https Frontend API URL of the Clerk instance. Set it in .env.");
        }
    }
}
