using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Expenses;

/// <summary>
/// Line item on a maintenance record (labor or part).
/// </summary>
public sealed class MaintenanceItem : AuditableEntity
{
    public Guid MaintenanceRecordId { get; set; }

    public MaintenanceRecord? MaintenanceRecord { get; set; }

    /// <summary>
    /// labor or part.
    /// </summary>
    public string ItemType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public Money UnitPrice { get; set; } = new(0);
}

