using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListCities;

public sealed class ListCitiesOutput
{
    public required IReadOnlyList<CatalogCityItem> Items { get; init; }
}
