namespace CarLedger.WebServices.Application.Catalog.Models;

public sealed class CatalogCityItem
{
    public required Guid Id { get; init; }

    public required string DaneCode { get; init; }

    public required string Name { get; init; }

    public required Guid DepartmentId { get; init; }

    public required string DepartmentName { get; init; }
}
