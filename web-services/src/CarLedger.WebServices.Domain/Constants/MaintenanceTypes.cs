namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>maintenance_records.maintenance_type</c>.</summary>
public static class MaintenanceTypes
{
    public const string Preventive = "preventive";
    public const string Corrective = "corrective";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Preventive,
        Corrective
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
