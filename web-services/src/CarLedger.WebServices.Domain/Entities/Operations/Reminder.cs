using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>
/// Reminder triggered by due date and/or due odometer.
/// </summary>
public sealed class Reminder : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public string ReminderType { get; set; } = string.Empty;

    public DateOnly? DueDate { get; set; }

    public int? DueOdometer { get; set; }

    public string Status { get; set; } = ReminderStatuses.Pending;

    public string? Channel { get; set; }

    public string? Notes { get; set; }
}

