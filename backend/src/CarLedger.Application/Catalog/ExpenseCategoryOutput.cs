namespace CarLedger.Application.Catalog;

/// <summary>
/// A category with the concepts the user can pick (KB §7.2). Fuel and maintenance have none: they come from
/// their own forms.
/// </summary>
public record ExpenseCategoryOutput(string Code, string Name, IReadOnlyList<ExpenseConceptOutput> Concepts);
