using System.Globalization;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Soft warnings of a fuel log (KB §14): a price per gallon out of the normal range, and km per gallon out of the
/// range of the vehicle's group. Both apply to gallons only; m³ and kWh have no ranges yet.
/// </summary>
public static class BuildFuelLogWarnings
{
    private static readonly CultureInfo Colombia = CultureInfo.GetCultureInfo("es-CO");

    public static List<MovementWarning> For(
        decimal amount,
        decimal quantity,
        FuelUnit unit,
        decimal? kmPerUnit,
        VehicleGroup group,
        MovementWarningRules rules)
    {
        List<MovementWarning> warnings = [];
        if (unit != FuelUnit.Gallon)
        {
            return warnings;
        }

        decimal pricePerGallon = Math.Round(amount / quantity, 0);
        if (!rules.PricePerGallon.Contains(pricePerGallon))
        {
            string price = pricePerGallon.ToString("N0", Colombia);
            warnings.Add(new MovementWarning(
                "fuel.price_out_of_range",
                $"El galón te salió a ${price}. Revisa el monto o la cantidad."));
        }

        bool isOutOfRange = kmPerUnit is not null && !rules.KmPerGallonFor(group).Contains(kmPerUnit.Value);
        if (isOutOfRange)
        {
            string value = kmPerUnit!.Value.ToString("N1", Colombia);
            warnings.Add(new MovementWarning(
                "fuel.efficiency_out_of_range",
                $"Con este tanqueo saldría a {value} km por galón, poco normal para este vehículo. Revisa el kilometraje o la cantidad."));
        }

        return warnings;
    }
}
