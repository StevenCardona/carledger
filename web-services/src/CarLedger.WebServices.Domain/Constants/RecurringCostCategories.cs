namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Closed set of recurring-cost category codes.</summary>
public static class RecurringCostCategories
{
    public const string Soat = "soat";
    public const string Technomechanical = "technomechanical";
    public const string Tax = "tax";
    public const string Insurance = "insurance";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Soat,
        Technomechanical,
        Tax,
        Insurance
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
