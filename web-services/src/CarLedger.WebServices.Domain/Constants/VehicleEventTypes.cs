namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>vehicle_events.type</c> (design B-06).</summary>
public static class VehicleEventTypes
{
    public const string Accident = "accident";
    public const string Inspection = "inspection";
    public const string Modification = "modification";
    public const string MajorRepair = "major_repair";
    public const string OwnershipChange = "ownership_change";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Accident,
        Inspection,
        Modification,
        MajorRepair,
        OwnershipChange,
        Other
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
