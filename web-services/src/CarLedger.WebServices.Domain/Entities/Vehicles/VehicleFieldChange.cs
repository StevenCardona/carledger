namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>
/// Append-only audit row for a single field change on a vehicle.
/// </summary>
public sealed class VehicleFieldChange : Entity
{
    public Guid VehicleId { get; set; }

    public Guid UserId { get; set; }

    public string FieldName { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTimeOffset ChangedAt { get; set; }
}

