using CarLedger.WebServices.Application.VehicleEvents.Models;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.UpdateVehicleEvent;

public sealed class UpdateVehicleEventOutput
{
    public required VehicleEventItem Event { get; init; }
}