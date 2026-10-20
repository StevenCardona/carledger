using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;

public sealed class ListVehicleActivitiesOutput
{
    public required IReadOnlyList<VehicleActivityItem> Items { get; init; }
}
