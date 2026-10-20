namespace CarLedger.WebServices.Domain.Entities.Common;

/// <summary>
/// Base for vehicle-linked events that always carry an event date and odometer reading.
/// </summary>
public abstract class VehicleEventEntity : AuditableEntity
{
    /// <summary>Calendar date of the event (local business day).</summary>
    public DateOnly EventDate { get; set; }

    /// <summary>Odometer reading at the time of the event (kilometers).</summary>
    public int Odometer { get; set; }
}
