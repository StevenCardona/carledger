using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// What the rules need to know about a vehicle. Its jurisdiction is its city of registration (KB §6.2).
/// </summary>
public record LegalVehicleProfile(
    VehicleType Type,
    VehicleGroup Group,
    ServiceType Service,
    Modality? Modality,
    int? DisplacementCc,
    int Year,
    DateOnly? RegistrationDate,
    string DepartmentDaneCode,
    string MunicipalityDaneCode);
