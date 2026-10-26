using CarLedger.WebServices.Application.VehicleEvents.Models;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.ListVehicleEvents;

public sealed class ListVehicleEventsOutput
{
    public required IReadOnlyList<VehicleEventItem> Items { get; init; }
}