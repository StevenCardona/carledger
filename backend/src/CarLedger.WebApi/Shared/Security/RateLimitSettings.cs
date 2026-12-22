namespace CarLedger.WebApi.Shared.Security;

/// <summary>
/// Settings of the <c>RateLimits</c> section: how many requests one user may make in a time window.
/// </summary>
public class RateLimitSettings
{
    public const string SectionName = "RateLimits";

    /// <summary>
    /// Reading a document with the AI (registration card, ID card, driving licence).
    /// </summary>
    public RateLimitPolicySettings Ai { get; set; } = new() { PermitLimit = 10, WindowSeconds = 60 };

    /// <summary>
    /// Uploading files.
    /// </summary>
    public RateLimitPolicySettings Uploads { get; set; } = new() { PermitLimit = 30, WindowSeconds = 60 };

    /// <summary>
    /// Every POST, PUT and DELETE of one user, on top of the policy of the route.
    /// </summary>
    public RateLimitPolicySettings Writes { get; set; } = new() { PermitLimit = 120, WindowSeconds = 60 };
}
