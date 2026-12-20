using CarLedger.Application.Shared.Text;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Turns the text the AI copied from a card into typed values. A value it does not understand is null, which
/// means "not read".
/// </summary>
public static class CardValueParser
{
    public static ServiceType? ParseService(string? text)
    {
        string normalized = TextNormalizer.Normalize(text);
        if (normalized.StartsWith("PARTICULAR"))
        {
            return ServiceType.Private;
        }

        if (normalized.StartsWith("PUBLICO"))
        {
            return ServiceType.Public;
        }

        return null;
    }

    /// <summary>
    /// The model year: four digits from 1900 on.
    /// </summary>
    public static int? ParseYear(string? text)
    {
        string digits = TextNormalizer.NormalizeDocumentNumber(text);
        bool isYear = digits.Length == 4 && int.Parse(digits) >= 1900;
        if (!isYear)
        {
            return null;
        }

        return int.Parse(digits);
    }

    /// <summary>
    /// Cylinder capacity: "1.197", "1197 CC" and "1197" are the same.
    /// </summary>
    public static int? ParseDisplacement(string? text)
    {
        string digits = TextNormalizer.NormalizeDocumentNumber(text);
        bool isNumber = digits.Length is > 0 and <= 5;
        if (!isNumber)
        {
            return null;
        }

        return int.Parse(digits);
    }

    /// <summary>
    /// A date as printed on Colombian documents: day, month and year, or year first.
    /// </summary>
    public static DateOnly? ParseDate(string? text)
    {
        string[] formats = ["d/M/yyyy", "dd/MM/yyyy", "d-M-yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "yyyy/MM/dd", "d.M.yyyy"];
        bool isDate = DateOnly.TryParseExact(text?.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateOnly date);
        if (!isDate)
        {
            return null;
        }

        return date;
    }

    /// <summary>
    /// Passengers or kilograms: the digits of the text, when it is a reasonable number.
    /// </summary>
    public static int? ParseCapacity(string? text)
    {
        string digits = TextNormalizer.NormalizeDocumentNumber(text);
        bool isNumber = digits.Length is > 0 and <= 6;
        if (!isNumber)
        {
            return null;
        }

        return int.Parse(digits);
    }

    public static FuelType? ParseFuel(string? text)
    {
        string normalized = TextNormalizer.Normalize(text);
        if (normalized.Length == 0)
        {
            return null;
        }

        bool hasGasoline = normalized.Contains("GASOLINA");
        bool hasNaturalGas = normalized.Contains("GAS NATURAL") || normalized.Contains("GNV") || normalized.Contains("GASOLINA - GAS");
        if (hasGasoline && hasNaturalGas)
        {
            return FuelType.GasolineNaturalGas;
        }

        if (normalized.Contains("HIBRIDO"))
        {
            return FuelType.Hybrid;
        }

        if (normalized.Contains("ELECTRIC"))
        {
            return FuelType.Electric;
        }

        if (normalized.Contains("DIESEL") || normalized.Contains("ACPM"))
        {
            return FuelType.Diesel;
        }

        if (hasNaturalGas)
        {
            return FuelType.NaturalGas;
        }

        if (hasGasoline)
        {
            return FuelType.Gasoline;
        }

        return null;
    }
}
