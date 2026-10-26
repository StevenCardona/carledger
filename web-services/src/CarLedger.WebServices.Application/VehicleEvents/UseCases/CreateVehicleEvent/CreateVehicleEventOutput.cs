using CarLedger.WebServices.Application.VehicleEvents.Models;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;

public sealed class CreateVehicleEventOutput
{
    public required VehicleEventItem Event { get; init; }
}