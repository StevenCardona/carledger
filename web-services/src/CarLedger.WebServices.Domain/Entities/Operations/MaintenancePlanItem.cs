namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>Interval item inside a maintenance plan (design B-09).</summary>
public sealed class MaintenancePlanItem : AuditableEntity
{
    public Guid PlanId { get; set; }

    public MaintenancePlan? Plan { get; set; }

    public string ConceptCode { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public int? IntervalKm { get; set; }

    public int? IntervalMonths { get; set; }

    public string? Notes { get; set; }
}
