namespace CarLedger.WebServices.Domain.Entities.Reference;

/// <summary>
/// Versioned regulatory rule (pico y placa, SOAT tariffs, etc.).
/// </summary>
public sealed class RegulatoryRule : AuditableEntity
{
    /// <summary>
    /// pico_y_placa, technical_inspection, soat, tax, other.
    /// </summary>
    public string RuleType { get; set; } = string.Empty;

    public Guid? CityId { get; set; }

    public City? City { get; set; }

    public Guid? DepartmentId { get; set; }

    public Department? Department { get; set; }

    public Guid? VehicleClassId { get; set; }

    public VehicleClass? VehicleClass { get; set; }

    public Guid? ServiceTypeId { get; set; }

    public VehicleServiceType? ServiceType { get; set; }

    public string ParametersJson { get; set; } = "{}";

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public string? SourceUrl { get; set; }

    public string? SourceHash { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTimeOffset? ApprovedAt { get; set; }
}

