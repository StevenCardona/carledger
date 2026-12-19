using CarLedger.WebServices.Application.Fleets.Models;

namespace CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;

public sealed class CreateFleetOutput
{
    public required FleetItem Fleet { get; init; }
}
