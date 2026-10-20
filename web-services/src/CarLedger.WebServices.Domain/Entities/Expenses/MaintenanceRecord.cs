namespace CarLedger.WebServices.Domain.Entities.Expenses;

/// <summary>
/// Optional maintenance detail for an expense (preventive/corrective).
/// </summary>
public sealed class MaintenanceRecord : AuditableEntity
{
    public Guid ExpenseId { get; set; }

    public Expense? Expense { get; set; }

    /// <summary>
    /// preventive or corrective.
    /// </summary>
    public string MaintenanceType { get; set; } = string.Empty;

    public string? WorkshopName { get; set; }

    public string? Notes { get; set; }

    public ICollection<MaintenanceItem> Items { get; set; } = new List<MaintenanceItem>();
}

