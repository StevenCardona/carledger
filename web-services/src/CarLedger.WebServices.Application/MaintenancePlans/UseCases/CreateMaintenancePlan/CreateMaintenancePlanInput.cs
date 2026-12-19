namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;

/// <summary>Admin load of a reference maintenance plan (design B-09); authenticated with the reference API key.</summary>
public sealed class CreateMaintenancePlanInput
{
    public Guid VehicleClassId { get; set; }

    /// <summary>When set, the plan replaces the class plan for that model.</summary>
    public Guid? ModelId { get; set; }

    /// <summary>Origin of the intervals; defaults to <c>reference</c>.</summary>
    public string? Source { get; set; }

    /// <summary>Defaults to the next version of the same class + model; must be higher than the current one.</summary>
    public int? Version { get; set; }

    public List<CreateMaintenancePlanItemInput> Items { get; set; } = [];
}

public sealed class CreateMaintenancePlanItemInput
{
    /// <summary>Lowercase code (<c>oil_change</c>, <c>brake_check</c>…); unknown codes become general maintenance.</summary>
    public string ConceptCode { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public int? IntervalKm { get; set; }

    public int? IntervalMonths { get; set; }

    public string? Notes { get; set; }
}
