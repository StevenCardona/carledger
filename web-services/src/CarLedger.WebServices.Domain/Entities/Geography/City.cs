namespace CarLedger.WebServices.Domain.Entities.Geography;

/// <summary>
/// City with DANE code used for residence and registration.
/// </summary>
public sealed class City : AuditableEntity
{
    public string DaneCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }

    public Department? Department { get; set; }
}

