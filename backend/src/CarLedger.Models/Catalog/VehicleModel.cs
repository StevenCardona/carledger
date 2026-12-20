using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Catalog;

/// <summary>
/// A line (línea) of a make. <see cref="Group"/> filters the autocomplete by the vehicle type being registered.
/// </summary>
public class VehicleModel : Entity
{
    public Guid MakeId { get; set; }

    public VehicleMake? Make { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public VehicleGroup Group { get; set; }
}
