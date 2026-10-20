using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;

public sealed class ListVehiclesOutput
{
    public required IReadOnlyList<VehicleListItem> Items { get; init; }
}
