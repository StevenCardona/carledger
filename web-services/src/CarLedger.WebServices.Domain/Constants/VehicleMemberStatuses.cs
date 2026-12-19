namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Membership lifecycle on <c>vehicle_members</c> (design B-01).</summary>
public static class VehicleMemberStatuses
{
    public const string Pending = "pending";
    public const string Active = "active";
    public const string Revoked = "revoked";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Pending,
        Active,
        Revoked
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
