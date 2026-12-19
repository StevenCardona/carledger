namespace CarLedger.WebServices.Domain.Entities.Fleets;

/// <summary>Named group of vehicles owned by a user (design B-02).</summary>
public sealed class Fleet : AuditableEntity
{
    public Guid OwnerUserId { get; set; }

    public User? OwnerUser { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<FleetVehicle> Vehicles { get; set; } = new List<FleetVehicle>();
}
