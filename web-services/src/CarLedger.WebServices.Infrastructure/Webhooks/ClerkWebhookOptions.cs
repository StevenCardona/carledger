namespace CarLedger.WebServices.Infrastructure.Webhooks;

/// <summary>Clerk/Svix webhook signing secret (F1-03).</summary>
public sealed class ClerkWebhookOptions
{
    public const string SectionName = "Clerk";

    /// <summary>
    /// Svix signing secret (<c>whsec_…</c>). Also accepted via env <c>CLERK_WEBHOOK_SECRET</c>.
    /// </summary>
    public string? WebhookSecret { get; set; }
}
