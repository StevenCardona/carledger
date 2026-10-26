namespace CarLedger.WebServices.Application.Catalog.Models;

public sealed class CatalogExpenseConceptItem
{
    public required string Code { get; init; }

    public required string Label { get; init; }

    public required string CategoryCode { get; init; }
}
