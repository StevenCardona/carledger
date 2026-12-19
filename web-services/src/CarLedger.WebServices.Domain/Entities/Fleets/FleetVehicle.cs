namespace CarLedger.WebServices.Domain.Entities.Fleets;

/// <summary>Membership of a vehicle in a fleet.</summary>
public sealed class FleetVehicle : AuditableEntity
{
    public Guid FleetId { get; set; }

    public Fleet? Fleet { get; set; }

    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }
}
