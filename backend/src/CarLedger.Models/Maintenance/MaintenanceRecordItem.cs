using CarLedger.Models.Catalog;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Maintenance;

/// <summary>
/// One kind of maintenance performed in a record (a record can have several).
/// </summary>
public class MaintenanceRecordItem : AuditableEntity
{
    public Guid MaintenanceRecordId { get; set; }

    public MaintenanceRecord? MaintenanceRecord { get; set; }

    public Guid MaintenanceTypeId { get; set; }

    public MaintenanceType? MaintenanceType { get; set; }

    /// <summary>
    /// Required when the type is "Otro".
    /// </summary>
    public string? OtherDescription { get; set; }
}
