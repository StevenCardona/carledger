using CarLedger.WebServices.Application.Fleets.Models;

namespace CarLedger.WebServices.Application.Fleets.UseCases.ListFleets;

public sealed class ListFleetsOutput
{
    public required IReadOnlyList<FleetItem> Items { get; init; }
}
