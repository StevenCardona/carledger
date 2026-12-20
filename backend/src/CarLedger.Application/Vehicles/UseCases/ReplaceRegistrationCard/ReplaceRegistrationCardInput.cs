using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;

/// <summary>
/// The second step of a new card, after reading it with <c>POST /api/vehicles/card-readings</c>. The first group is what
/// the card also says: the server compares it with the card (KB §5.2). What the card does not show keeps its value.
/// <see cref="Type"/> is only needed when the new card no longer fits the current type, and <see cref="Modality"/>
/// when the current modality no longer fits the new type or service.
/// </summary>
public record ReplaceRegistrationCardInput(
    Guid CardReadingId,
    string? Plate,
    string? VehicleClass,
    ServiceType? Service,
    string? Brand,
    string? Line,
    int? Year,
    int? DisplacementCc,
    FuelType? Fuel,
    VehicleType? Type,
    Modality? Modality,
    ModalityDetails? ModalityDetails,
    Guid? RegistrationMunicipalityId,
    bool? IsInMyName);
