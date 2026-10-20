namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Vehicle manufacturer in the catalog (e.g. Suzuki, Honda).
/// </summary>
public sealed class VehicleMake : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<VehicleModel> Models { get; set; } = new List<VehicleModel>();
}

