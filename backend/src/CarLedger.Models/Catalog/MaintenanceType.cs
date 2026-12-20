using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// A kind of maintenance of the catalog (KB §8.1). Reference intervals live in <c>rules/maintenance.json</c>.
/// </summary>
public class MaintenanceType : Entity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    /// <summary>
    /// "Otro" asks for a description.
    /// </summary>
    public bool RequiresDescription { get; set; }
}
