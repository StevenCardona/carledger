namespace CarLedger.WebServices.Application.Fleets.Models;

public sealed class FleetItem
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required IReadOnlyList<Guid> VehicleIds { get; init; }
}
