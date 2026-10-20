using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;

public sealed class ListExpenseCategoriesOutput
{
    public required IReadOnlyList<CatalogExpenseCategoryItem> Items { get; init; }
}
