namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Legal service type on registration (particular, public, etc.).
/// </summary>
public sealed class VehicleServiceType : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}

