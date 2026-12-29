using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.People;

public record CurrentVehicleOutput(
    Guid VehicleId,
    string Plate,
    string MunicipalityName,
    ServiceType Service,
    Guid? CoverPhotoId,
    AssignmentRole Role);
