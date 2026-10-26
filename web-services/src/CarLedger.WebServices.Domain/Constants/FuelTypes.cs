namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Allowed values for <c>fuel_logs.fuel_type</c> (design B-04).</summary>
public static class FuelTypes
{
    public const string Regular = "regular";
    public const string Extra = "extra";
    public const string Diesel = "diesel";
    public const string Gnv = "gnv";
    public const string Electric = "electric";

    /// <summary>Legacy alias kept for existing rows / clients.</summary>
    public const string Corriente = "corriente";

    /// <summary>Legacy alias for GNV.</summary>
    public const string Gas = "gas";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
    {
        Regular,
        Extra,
        Diesel,
        Gnv,
        Electric
    };

    private static readonly IReadOnlyDictionary<string, string> Aliases =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Corriente] = Regular,
            [Gas] = Gnv,
            ["gasolina"] = Regular,
            ["corriente"] = Regular
        };

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();
        return All.Contains(normalized) || Aliases.ContainsKey(normalized);
    }

    /// <summary>Maps aliases to the design enum; defaults to <see cref="Regular"/>.</summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Regular;
        }

        var normalized = value.Trim().ToLowerInvariant();
        if (Aliases.TryGetValue(normalized, out var mapped))
        {
            return mapped;
        }

        return All.Contains(normalized) ? normalized : Regular;
    }
}
