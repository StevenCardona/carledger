namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>Reference maintenance plan by class or model (design B-09).</summary>
public sealed class MaintenancePlan : AuditableEntity
{
    public Guid VehicleClassId { get; set; }

    public VehicleClass? VehicleClass { get; set; }

    public Guid? ModelId { get; set; }

    public VehicleModel? Model { get; set; }

    public string Source { get; set; } = "reference";

    public int Version { get; set; } = 1;

    public ICollection<MaintenancePlanItem> Items { get; set; } = new List<MaintenancePlanItem>();
}
