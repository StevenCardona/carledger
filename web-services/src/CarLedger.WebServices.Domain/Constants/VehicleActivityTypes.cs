namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>vehicle_activities.activity_type</c>.</summary>
public static class VehicleActivityTypes
{
    public const string Personal = "personal";
    public const string Taxi = "taxi";
    public const string Platform = "platform";
    public const string Contract = "contract";
    public const string Cargo = "cargo";
    public const string Delivery = "delivery";
    public const string Rental = "rental";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Personal,
        Taxi,
        Platform,
        Contract,
        Cargo,
        Delivery,
        Rental,
        Other
    };

    /// <summary>Vehicle use (design §2): personal when no activity or personal; otherwise work.</summary>
    public static string UseFor(string? activityType) =>
        string.IsNullOrWhiteSpace(activityType)
        || string.Equals(activityType, Personal, StringComparison.OrdinalIgnoreCase)
            ? VehicleUses.Personal
            : VehicleUses.Work;

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
