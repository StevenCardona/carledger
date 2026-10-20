using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Incomes;

/// <summary>
/// Income entry for a vehicle linked to an activity.
/// </summary>
public sealed class Income : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid ActivityId { get; set; }

    public VehicleActivity? Activity { get; set; }

    public Money Amount { get; set; } = new(0);

    public DateOnly EventDate { get; set; }

    public int? Odometer { get; set; }

    public string Period { get; set; } = string.Empty;

    public string? Description { get; set; }
}

