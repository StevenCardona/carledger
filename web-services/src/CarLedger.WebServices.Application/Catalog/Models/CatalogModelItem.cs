namespace CarLedger.WebServices.Application.Catalog.Models;

public sealed class CatalogModelItem
{
    public required Guid Id { get; init; }

    public required Guid MakeId { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }
}
