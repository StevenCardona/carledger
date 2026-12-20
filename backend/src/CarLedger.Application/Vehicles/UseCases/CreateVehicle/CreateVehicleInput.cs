using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.UseCases.CreateVehicle;

/// <summary>
/// The vehicle form. The first group is what the registration card also says: the server compares it with the card,
/// never the other way round. A card field the AI could not read is taken from here; one it read is taken from the
/// card. The second group is what the card never says.
/// </summary>
public record CreateVehicleInput(
    Guid CardReadingId,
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
    int? Axles,
    string? EngineNumber,
    string? Vin,
    string? SerialNumber,
    string? ChassisNumber,
    string? TransitLicenceNumber,
    string? TransitAuthority,
    DateOnly? RegistrationDate,
    VehicleType? Type,
    Modality? Modality,
    ModalityDetails? ModalityDetails,
    Guid? RegistrationMunicipalityId,
    int? Km,
    bool? IsInMyName,
    DateOnly? PurchaseDate,
    decimal? PurchasePrice,
    decimal? TaxAppraisal);
