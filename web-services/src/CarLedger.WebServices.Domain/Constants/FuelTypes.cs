namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>fuel_logs.fuel_type</c> (Colombia MVP).</summary>
public static class FuelTypes
{
    public const string Corriente = "corriente";
    public const string Extra = "extra";
    public const string Diesel = "diesel";
    public const string Gas = "gas";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Corriente,
        Extra,
        Diesel,
        Gas
    };

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim().ToLowerInvariant());

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();
}
