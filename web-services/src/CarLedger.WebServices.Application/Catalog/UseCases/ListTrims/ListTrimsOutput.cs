using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;

public sealed class ListTrimsOutput
{
    public required IReadOnlyList<CatalogTrimItem> Items { get; init; }
}
