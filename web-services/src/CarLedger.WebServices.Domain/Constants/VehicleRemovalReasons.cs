namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>vehicles.removal_reason</c> (design VD-07).</summary>
public static class VehicleRemovalReasons
{
    public const string Sold = "sold";
    public const string NoLonger = "no_longer";
    public const string Mistake = "mistake";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Sold,
        NoLonger,
        Mistake
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}

/// <summary>Vehicle use derived from the current activity (design §2).</summary>
public static class VehicleUses
{
    public const string Personal = "personal";
    public const string Work = "work";
}

/// <summary>Movement kinds for <c>GET /movements</c>.</summary>
public static class MovementKinds
{
    public const string All = "all";
    public const string Expense = "expense";
    public const string Fuel = "fuel";
    public const string Income = "income";

    public static readonly IReadOnlySet<string> Filters = new HashSet<string>(StringComparer.Ordinal)
    {
        All,
        Expense,
        Fuel,
        Income
    };

    public static bool IsValidFilter(string? value) =>
        !string.IsNullOrWhiteSpace(value) && Filters.Contains(value.Trim().ToLowerInvariant());
}
