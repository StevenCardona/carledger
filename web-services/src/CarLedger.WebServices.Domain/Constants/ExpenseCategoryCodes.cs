namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Active expense category codes (design §6.3). Legacy annual/ownership are inactive.</summary>
public static class ExpenseCategoryCodes
{
    public const string Fuel = "fuel";
    public const string Maintenance = "maintenance";
    public const string Documents = "documents";
    public const string Other = "other";

    public const string LegacyAnnual = "annual";
    public const string LegacyOwnership = "ownership";

    public static readonly IReadOnlySet<string> Active = new HashSet<string>(StringComparer.Ordinal)
    {
        Fuel,
        Maintenance,
        Documents,
        Other
    };

    /// <summary>Spanish display labels (single source for web and mobile).</summary>
    public static string Label(string categoryCode) =>
        categoryCode switch
        {
            Fuel => "Combustible",
            Maintenance => "Mantenimiento",
            Documents => "Documentos e impuestos",
            Other => "Otros",
            _ => "Otros"
        };

    /// <summary>Maps legacy category codes onto the four active ones.</summary>
    public static string NormalizeLegacy(string? categoryCode) =>
        categoryCode switch
        {
            Fuel => Fuel,
            Maintenance => Maintenance,
            Documents or LegacyAnnual or LegacyOwnership => Documents,
            _ => Other
        };
}
