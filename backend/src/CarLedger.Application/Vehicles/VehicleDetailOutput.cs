using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// A vehicle with its card data, what it does, purchase data and appraisal. The owner printed on the card is never returned.
/// </summary>
public record VehicleDetailOutput(
    Guid Id,
    string MakeName,
    string LineName,
    int Year,
    string Plate,
    string MunicipalityName,
    VehicleType Type,
    ServiceType Service,
    Modality? Modality,
    ModalityDetails? ModalityDetails,
    int? CurrentKm,
    VehicleStatus Status,
    bool? IsInUserName,
    Guid? CoverPhotoId,
    IReadOnlyList<Guid> PhotoIds,
    string VehicleClass,
    FuelType Fuel,
    int? DisplacementCc,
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
    DateOnly? PurchaseDate,
    decimal? PurchasePrice,
    decimal? TaxAppraisal,
    decimal? EstimatedValue,
    decimal? MonthlyLegalCost,
    IReadOnlyList<VehicleAssignedPersonOutput> AssignedPeople);
