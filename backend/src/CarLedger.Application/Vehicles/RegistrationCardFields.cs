using CarLedger.Application.Shared.Text;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// What the card says, as typed values the form can show (and lock). A value is null when the card does not show it.
/// The owner is left out: it is only used by the server to check "in my name".
/// </summary>
public record RegistrationCardFields(
    string? Plate,
    string? VehicleClass,
    ServiceType? Service,
    string? Brand,
    string? Line,
    int? Year,
    int? DisplacementCc,
    FuelType? Fuel,
    string? Color,
    string? BodyType,
    int? Capacity,
    string? EngineNumber,
    string? Vin,
    string? SerialNumber,
    string? ChassisNumber,
    string? TransitLicenceNumber,
    string? TransitAuthority,
    DateOnly? RegistrationDate)
{
    public static RegistrationCardFields From(RegistrationCardReading card)
    {
        RegistrationCardFields fields = new(
            NullWhenEmpty(TextNormalizer.NormalizePlate(card.Plate)),
            NullWhenEmpty(TextNormalizer.Normalize(card.VehicleClass)),
            CardValueParser.ParseService(card.ServiceType),
            NullWhenEmpty(card.Brand?.Trim()),
            NullWhenEmpty(card.Line?.Trim()),
            CardValueParser.ParseYear(card.Model),
            CardValueParser.ParseDisplacement(card.DisplacementCc),
            CardValueParser.ParseFuel(card.Fuel),
            NullWhenEmpty(card.Color?.Trim()),
            NullWhenEmpty(card.BodyType?.Trim()),
            CardValueParser.ParseCapacity(card.Capacity),
            NullWhenEmpty(card.EngineNumber?.Trim()),
            NullWhenEmpty(card.Vin?.Trim()),
            NullWhenEmpty(card.SerialNumber?.Trim()),
            NullWhenEmpty(card.ChassisNumber?.Trim()),
            NullWhenEmpty(card.LicenceNumber?.Trim()),
            NullWhenEmpty(card.TransitAuthority?.Trim()),
            CardValueParser.ParseDate(card.RegistrationDate));

        return fields;
    }

    private static string? NullWhenEmpty(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value;
    }
}
