using CarLedger.WebServices.Application.Fleets.Models;

namespace CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;

public sealed class UpdateFleetOutput
{
    public required FleetItem Fleet { get; init; }
}
