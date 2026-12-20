using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// A vehicle make of the autocomplete catalog. A make missing here is typed as free text.
/// </summary>
public class VehicleMake : Entity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public List<VehicleModel> Models { get; set; } = [];
}
