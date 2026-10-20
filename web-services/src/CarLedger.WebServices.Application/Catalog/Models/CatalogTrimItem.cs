namespace CarLedger.WebServices.Application.Catalog.Models;

public sealed class CatalogTrimItem
{
    public required Guid Id { get; init; }

    public required Guid ModelId { get; init; }

    public required string Code { get; init; }

    public required string Name { get; init; }

    public int? ProductionStartYear { get; init; }

    public int? ProductionEndYear { get; init; }

    public string? Engine { get; init; }

    public int? DisplacementCc { get; init; }

    public string? FuelType { get; init; }

    public string? Transmission { get; init; }

    public decimal? OfficialConsumptionKmPerGallon { get; init; }
}
