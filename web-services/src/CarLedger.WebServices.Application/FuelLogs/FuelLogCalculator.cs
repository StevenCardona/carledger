using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Application.FuelLogs;

internal static class FuelLogCalculator
{
    public const decimal MinGallons = 0.1m;
    public const decimal MaxGallons = 300m;
    public const decimal MaxAmount = 999_999_999m;

    /// <summary>Returns the total and the derived price per gallon (total / gallons, 2 decimals).</summary>
    public static (decimal Amount, decimal PricePerGallon) Resolve(
        decimal gallons,
        decimal? amount,
        decimal? pricePerGallon)
    {
        var total = amount is > 0
            ? Math.Round(amount.Value, 2, MidpointRounding.AwayFromZero)
            : Math.Round(gallons * (pricePerGallon ?? 0), 2, MidpointRounding.AwayFromZero);
        var price = gallons > 0
            ? Math.Round(total / gallons, 2, MidpointRounding.AwayFromZero)
            : 0m;
        return (total, price);
    }

    public static string NormalizeFuelType(string? value) => FuelTypes.Normalize(value);

    public static string Description(bool isFullTank) => isFullTank ? "Tanqueo lleno" : "Tanqueo";
}
