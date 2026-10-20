namespace CarLedger.WebServices.Application.Catalog.Models;

public sealed class CatalogExpenseCategoryItem
{
    public required Guid Id { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }

    public required string Group { get; init; }
}
