namespace CarLedger.Application.People;

/// <summary>
/// Current assignments of a vehicle and the ended ones (newest first).
/// </summary>
public record VehicleAssignmentsOutput(IReadOnlyList<AssignmentOutput> Current, IReadOnlyList<AssignmentOutput> History);
