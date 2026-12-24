namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// The driving licence categories that exist in Colombia (normativa §15 lists the ones v1 uses).
/// </summary>
public static class LicenceCategoryCodes
{
    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        "A1", "A2", "B1", "B2", "B3", "C1", "C2", "C3"
    };
}
