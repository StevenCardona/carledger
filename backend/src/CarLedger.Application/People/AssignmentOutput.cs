using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// Who drives or helps in a vehicle and since when. ValidTo null = current; warnings only for current assignments.
/// </summary>
public record AssignmentOutput(
    Guid Id,
    Guid VehicleId,
    string Plate,
    Guid PersonId,
    string PersonName,
    AssignmentRole Role,
    DateOnly ValidFrom,
    DateOnly? ValidTo,
    IReadOnlyList<AssignmentWarning> Warnings);
