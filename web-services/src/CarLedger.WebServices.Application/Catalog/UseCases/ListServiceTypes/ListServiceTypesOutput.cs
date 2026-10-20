using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;

public sealed class ListServiceTypesOutput
{
    public required IReadOnlyList<CatalogServiceTypeItem> Items { get; init; }
}
