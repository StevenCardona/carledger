namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Buyer-sheet transmission values (design B-12).</summary>
public static class VehicleTransmissionTypes
{
    public const string Manual = "manual";
    public const string Automatic = "automatic";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Manual,
        Automatic
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
