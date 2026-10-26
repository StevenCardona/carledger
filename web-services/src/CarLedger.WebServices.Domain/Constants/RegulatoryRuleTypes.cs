namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Approved <c>regulatory_rules.rule_type</c> values (F1-01).</summary>
public static class RegulatoryRuleTypes
{
    public const string PicoYPlaca = "pico_y_placa";
    public const string SoatRate = "soat_rate";
    public const string TecnomecanicaRule = "tecnomecanica_rule";
    public const string FuelPrice = "fuel_price";
    public const string VehicleTaxRate = "vehicle_tax_rate";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        PicoYPlaca,
        SoatRate,
        TecnomecanicaRule,
        FuelPrice,
        VehicleTaxRate
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim());
}
