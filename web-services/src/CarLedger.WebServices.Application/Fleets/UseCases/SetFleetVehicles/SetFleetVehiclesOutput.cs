using CarLedger.WebServices.Application.Fleets.Models;

namespace CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;

public sealed class SetFleetVehiclesOutput
{
    public required FleetItem Fleet { get; init; }
}
