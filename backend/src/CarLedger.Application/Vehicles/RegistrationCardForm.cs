using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// The values of the vehicle form that the registration card also states, as the user sent them.
/// </summary>
public record RegistrationCardForm(
    string? Plate,
    string? VehicleClass,
    ServiceType? Service,
    string? Brand,
    string? Line,
    int? Year,
    int? DisplacementCc,
    FuelType? Fuel);
