namespace CarLedger.WebServices.Domain.Constants;

public static class ProviderStatuses
{
    public const string Active = "active";
    public const string Merged = "merged";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Active,
        Merged
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
