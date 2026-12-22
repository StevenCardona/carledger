using CarLedger.Models.People;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// A person currently assigned to a vehicle, with their role in it.
/// </summary>
public record VehicleAssignedPersonOutput(Guid PersonId, string FullName, AssignmentRole Role);
