namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Closed set of reminder type codes.</summary>
public static class ReminderTypes
{
    public const string Soat = "soat";
    public const string Technomechanical = "technomechanical";
    public const string Tax = "tax";
    public const string Insurance = "insurance";
    public const string Oil = "oil";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Soat,
        Technomechanical,
        Tax,
        Insurance,
        Oil,
        Other
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
