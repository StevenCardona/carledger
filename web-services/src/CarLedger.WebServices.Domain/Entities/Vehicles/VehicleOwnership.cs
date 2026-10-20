namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>
/// Ownership interval for a vehicle; EndedOn null means current owner.
/// </summary>
public sealed class VehicleOwnership : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid UserId { get; set; }

    public User? User { get; set; }

    public DateOnly StartedOn { get; set; }

    /// <summary>
    /// Null means the ownership is currently active.
    /// </summary>
    public DateOnly? EndedOn { get; set; }
}

