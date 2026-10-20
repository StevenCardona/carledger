using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public sealed class ChangeVehicleActivityOutput
{
    public required VehicleActivityItem Activity { get; init; }
}
