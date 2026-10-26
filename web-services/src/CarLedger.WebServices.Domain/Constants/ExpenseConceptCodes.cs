namespace CarLedger.WebServices.Domain.Constants;

/// <summary>
/// The seven user-facing expense concepts (design §6.3) and their derived category.
/// Fuel is never a user concept: it only exists through fuel logs.
/// </summary>
public static class ExpenseConceptCodes
{
    public const string OilChange = "oil_change";
    public const string MaintenanceGeneral = "maintenance_general";
    public const string Soat = "soat";
    public const string Tecnomecanica = "tecnomecanica";
    public const string VehicleTax = "vehicle_tax";
    public const string Insurance = "insurance";
    public const string Other = "other";

    /// <summary>Message returned (422) when a fuel expense is attempted through the expenses API.</summary>
    public const string FuelNotAllowedMessage = "El combustible se registra con 'Registrar tanqueo'.";

    public sealed record Definition(string Code, string Label, string CategoryCode);

    /// <summary>Ordered list exposed by <c>GET /catalog/expense-concepts</c>.</summary>
    public static readonly IReadOnlyList<Definition> All =
    [
        new(OilChange, "Cambio de aceite", ExpenseCategoryCodes.Maintenance),
        new(MaintenanceGeneral, "Mantenimiento o reparación", ExpenseCategoryCodes.Maintenance),
        new(Soat, "SOAT", ExpenseCategoryCodes.Documents),
        new(Tecnomecanica, "Tecnomecánica", ExpenseCategoryCodes.Documents),
        new(VehicleTax, "Impuesto vehicular", ExpenseCategoryCodes.Documents),
        new(Insurance, "Seguro", ExpenseCategoryCodes.Documents),
        new(Other, "Otro gasto", ExpenseCategoryCodes.Other)
    ];

    private static readonly IReadOnlyDictionary<string, Definition> ByCode =
        All.ToDictionary(item => item.Code, StringComparer.Ordinal);

    private static readonly IReadOnlySet<string> FuelAliases = new HashSet<string>(StringComparer.Ordinal)
    {
        "fuel",
        "combustible",
        "gasolina",
        "tanqueo",
        "fuel_log"
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && ByCode.ContainsKey(Normalize(value));

    /// <summary>True when the code is a fuel concept or alias (never accepted as an expense concept).</summary>
    public static bool IsFuel(string? value) =>
        !string.IsNullOrWhiteSpace(value) && FuelAliases.Contains(Normalize(value));

    public static Definition? Find(string? value) =>
        !string.IsNullOrWhiteSpace(value) && ByCode.TryGetValue(Normalize(value), out var definition)
            ? definition
            : null;

    public static string? CategoryCodeFor(string? conceptCode) => Find(conceptCode)?.CategoryCode;

    public static string LabelFor(string? conceptCode) => Find(conceptCode)?.Label ?? string.Empty;
}
