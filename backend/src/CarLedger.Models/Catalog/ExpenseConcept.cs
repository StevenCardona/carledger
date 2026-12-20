using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// What an expense was for (KB §7.2). Fuel and maintenance concepts exist to classify what the fuel logs and
/// maintenance records create, so the user cannot pick them (<see cref="IsUserSelectable"/>).
/// </summary>
public class ExpenseConcept : Entity
{
    public Guid CategoryId { get; set; }

    public ExpenseCategory? Category { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsUserSelectable { get; set; } = true;

    /// <summary>
    /// "Otro gasto" asks for a description.
    /// </summary>
    public bool RequiresDescription { get; set; }
}
