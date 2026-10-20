namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Vehicle model belonging to a make (e.g. Swift, CB).
/// </summary>
public sealed class VehicleModel : AuditableEntity
{
    public Guid MakeId { get; set; }

    public VehicleMake? Make { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<VehicleTrim> Trims { get; set; } = new List<VehicleTrim>();
}

