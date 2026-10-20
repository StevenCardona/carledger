using CarLedger.WebServices.Application.Catalog.Models;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;

public sealed class ListVehicleClassesOutput
{
    public required IReadOnlyList<CatalogVehicleClassItem> Items { get; init; }
}
