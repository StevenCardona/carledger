namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>vehicle_activities.activity_type</c>.</summary>
public static class VehicleActivityTypes
{
    public const string Personal = "personal";
    public const string Taxi = "taxi";
    public const string Platform = "platform";
    public const string Contract = "contract";
    public const string Cargo = "cargo";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Personal,
        Taxi,
        Platform,
        Contract,
        Cargo,
        Other
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
