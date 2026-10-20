namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>maintenance_items.item_type</c>.</summary>
public static class MaintenanceItemTypes
{
    public const string Labor = "labor";
    public const string Part = "part";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Labor,
        Part
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
