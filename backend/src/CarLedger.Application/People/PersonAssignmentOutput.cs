using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// One vehicle a person drives or drove; ValidTo null = current.
/// </summary>
public record PersonAssignmentOutput(
    Guid AssignmentId,
    Guid VehicleId,
    string Plate,
    string MakeName,
    string LineName,
    AssignmentRole Role,
    DateOnly ValidFrom,
    DateOnly? ValidTo);
