using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseConcepts;

public sealed class ListExpenseConceptsOutput
{
    public required IReadOnlyList<CatalogExpenseConceptItem> Items { get; init; }
}
