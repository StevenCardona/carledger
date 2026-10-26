using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>
/// Something that is coming up for a vehicle: a document due date or a maintenance by km/date.
/// Replaces reminders and recurring costs (design UX-05).
/// </summary>
public sealed class PendingItem : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    /// <summary>One of the seven expense concepts (design §6.3).</summary>
    public string ConceptCode { get; set; } = string.Empty;

    /// <summary>Required when <see cref="ConceptCode"/> is <c>other</c>.</summary>
    public string? Title { get; set; }

    public DateOnly? DueDate { get; set; }

    public int? DueOdometerKm { get; set; }

    public int? RepeatEveryMonths { get; set; }

    public int? RepeatEveryKm { get; set; }

    public decimal? EstimatedAmount { get; set; }

    public int NotifyDaysBefore { get; set; } = PendingItemDefaults.NotifyDaysBefore;

    public int NotifyKmBefore { get; set; } = PendingItemDefaults.NotifyKmBefore;

    public string? Notes { get; set; }

    public string Status { get; set; } = PendingItemStatuses.Pending;

    public DateTimeOffset? CompletedAt { get; set; }

    public Guid? CompletedExpenseId { get; set; }

    public Expense? CompletedExpense { get; set; }

    /// <summary>Optional link to a suggested maintenance plan item (design B-09).</summary>
    public Guid? PlanItemId { get; set; }

    public MaintenancePlanItem? PlanItem { get; set; }

    public Guid CreatedByUserId { get; set; }
}
