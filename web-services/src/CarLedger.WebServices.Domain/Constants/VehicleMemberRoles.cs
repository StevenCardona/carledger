namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Roles on <c>vehicle_members</c> (design B-01).</summary>
public static class VehicleMemberRoles
{
    public const string Owner = "owner";
    public const string Admin = "admin";
    public const string Collaborator = "collaborator";
    public const string Viewer = "viewer";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Owner,
        Admin,
        Collaborator,
        Viewer
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
