using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.People;

/// <summary>
/// One vehicle a person drives or drove; ValidTo null = current.
/// </summary>
public record PersonAssignmentOutput(
    Guid AssignmentId,
    Guid VehicleId,
    string Plate,
    string MunicipalityName,
    ServiceType Service,
    string MakeName,
    string LineName,
    Guid? CoverPhotoId,
    AssignmentRole Role,
    DateOnly ValidFrom,
    DateOnly? ValidTo);
