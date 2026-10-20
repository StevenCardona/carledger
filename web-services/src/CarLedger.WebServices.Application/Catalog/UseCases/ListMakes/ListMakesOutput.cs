using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;

public sealed class ListMakesOutput
{
    public required IReadOnlyList<CatalogMakeItem> Items { get; init; }
}
