namespace CarLedger.WebServices.Domain.Entities.Catalog;

/// <summary>
/// Trim / version of a model (years, engine, fuel, transmission).
/// </summary>
public sealed class VehicleTrim : AuditableEntity
{
    public Guid ModelId { get; set; }

    public VehicleModel? Model { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int? ProductionStartYear { get; set; }

    public int? ProductionEndYear { get; set; }

    public string? Engine { get; set; }

    public int? DisplacementCc { get; set; }

    public string? FuelType { get; set; }

    public string? Transmission { get; set; }

    public decimal? OfficialConsumptionKmPerGallon { get; set; }
}

