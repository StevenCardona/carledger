namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Typed expense category used to classify spending (seeded codes).
/// </summary>
public sealed class ExpenseCategory : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// fuel, maintenance, documents, other (legacy: annual, ownership).
    /// </summary>
    public string Group { get; set; } = string.Empty;

    /// <summary>
    /// False for retired categories (annual, ownership) kept for referential integrity.
    /// </summary>
    public bool IsActive { get; set; } = true;
}
