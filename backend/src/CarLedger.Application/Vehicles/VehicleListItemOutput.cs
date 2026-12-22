using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// A vehicle as the list shows it. The driver arrives with BC-08 and the month figures with BC-12 (D-35).
/// </summary>
public record VehicleListItemOutput(
    Guid Id,
    string MakeName,
    string LineName,
    int Year,
    string Plate,
    string MunicipalityName,
    VehicleType Type,
    ServiceType Service,
    Modality? Modality,
    int? CurrentKm,
    VehicleStatus Status,
    bool? IsInUserName,
    Guid? CoverPhotoId,
    IReadOnlyList<Guid> PhotoIds,
    IReadOnlyList<VehicleAssignedPersonOutput> AssignedPeople);
