namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The allowed range of a plan interval, used by the rules file and by the user's changes.
/// </summary>
public static class MaintenanceLimits
{
    public const int MinIntervalKm = 100;
    public const int MaxIntervalKm = 1_000_000;
    public const int MinIntervalMonths = 1;
    public const int MaxIntervalMonths = 120;
}
