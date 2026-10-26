namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>Important history event on a vehicle (design B-06). Table <c>vehicle_events</c>.</summary>
public sealed class VehicleEvent : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public string Type { get; set; } = string.Empty;

    public DateOnly EventDate { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? OdometerKm { get; set; }

    public Guid? ExpenseId { get; set; }

    public Expense? Expense { get; set; }

    public Guid? CreatedByUserId { get; set; }
}
