namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Physical vehicle class (motorcycle, automobile, truck, etc.).
/// </summary>
public sealed class VehicleClass : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Physical group: moto, light, passenger, cargo.
    /// </summary>
    public string Group { get; set; } = string.Empty;
}

