using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Incomes;

/// <summary>
/// One-off income entry for a vehicle. The activity is internal and optional.
/// </summary>
public sealed class Income : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    /// <summary>Current activity at creation time, or null (personal vehicles, favors).</summary>
    public Guid? ActivityId { get; set; }

    public VehicleActivity? Activity { get; set; }

    public Money Amount { get; set; } = new(0);

    public DateOnly EventDate { get; set; }

    public int? Odometer { get; set; }

    /// <summary>Legacy period label (daily, weekly…). Optional and hidden from the UI.</summary>
    public string? Period { get; set; }

    public string? Description { get; set; }

    /// <summary>Set when generated from an <see cref="IncomeSchedule"/> (design B-07).</summary>
    public Guid? ScheduleId { get; set; }

    public IncomeSchedule? Schedule { get; set; }

    public Guid? CreatedByUserId { get; set; }
}
