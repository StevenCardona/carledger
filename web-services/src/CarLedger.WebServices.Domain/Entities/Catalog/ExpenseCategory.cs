namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Typed expense category used to classify spending (seeded codes).
/// </summary>
public sealed class ExpenseCategory : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// maintenance, fuel, annual, ownership, other.
    /// </summary>
    public string Group { get; set; } = string.Empty;
}

