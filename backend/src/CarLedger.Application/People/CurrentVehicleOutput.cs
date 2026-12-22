using CarLedger.Models.People;

namespace CarLedger.Application.People;

public record CurrentVehicleOutput(Guid VehicleId, string Plate, AssignmentRole Role);
