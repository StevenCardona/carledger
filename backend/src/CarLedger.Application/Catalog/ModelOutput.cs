using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Catalog;

public record ModelOutput(Guid Id, string Name, VehicleGroup Group);
