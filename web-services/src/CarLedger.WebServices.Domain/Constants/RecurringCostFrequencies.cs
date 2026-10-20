namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Closed set of recurring-cost frequency codes.</summary>
public static class RecurringCostFrequencies
{
    public const string Yearly = "yearly";
    public const string Monthly = "monthly";
    public const string Once = "once";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Yearly,
        Monthly,
        Once
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
