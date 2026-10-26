namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Provider categories (design B-03).</summary>
public static class ProviderTypes
{
    public const string Workshop = "workshop";
    public const string FuelStation = "fuel_station";
    public const string CarWash = "car_wash";
    public const string Tow = "tow";
    public const string Insurer = "insurer";
    public const string Tramitador = "tramitador";
    public const string PartsStore = "parts_store";
    public const string Other = "other";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Workshop,
        FuelStation,
        CarWash,
        Tow,
        Insurer,
        Tramitador,
        PartsStore,
        Other
    };

    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string? value) =>
        !string.IsNullOrWhiteSpace(value) && All.Contains(Normalize(value));
}
