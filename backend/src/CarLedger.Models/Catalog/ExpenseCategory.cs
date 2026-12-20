using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// Category of expense concepts (KB §7.2). The server derives the category from the concept.
/// </summary>
public class ExpenseCategory : Entity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public List<ExpenseConcept> Concepts { get; set; } = [];
}
