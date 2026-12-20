namespace CarLedger.WebApi.Shared.Security;

public class RateLimitPolicySettings
{
    public int PermitLimit { get; set; }

    public int WindowSeconds { get; set; }
}
