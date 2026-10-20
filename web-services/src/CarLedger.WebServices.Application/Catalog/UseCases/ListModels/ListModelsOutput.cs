using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListModels;

public sealed class ListModelsOutput
{
    public required IReadOnlyList<CatalogModelItem> Items { get; init; }
}
