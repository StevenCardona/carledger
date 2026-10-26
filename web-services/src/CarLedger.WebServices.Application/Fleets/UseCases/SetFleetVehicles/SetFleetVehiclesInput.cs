namespace CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;

public sealed class SetFleetVehiclesInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid FleetId { get; set; }

    public required IReadOnlyList<Guid> VehicleIds { get; set; }
}
