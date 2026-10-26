namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;

public sealed class UpdateVehicleInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public Guid? TrimId { get; set; }

    /// <summary>Catalog make; null when <see cref="CustomMake"/> is used.</summary>
    public Guid? MakeId { get; set; }

    /// <summary>Catalog model; null when <see cref="CustomModel"/> is used.</summary>
    public Guid? ModelId { get; set; }

    /// <summary>Free-text make ("No lo encuentro"); requires <see cref="CustomModel"/>.</summary>
    public string? CustomMake { get; set; }

    /// <summary>Free-text model ("No lo encuentro"); requires <see cref="CustomMake"/>.</summary>
    public string? CustomModel { get; set; }

    public required Guid VehicleClassId { get; set; }

    public required Guid ServiceTypeId { get; set; }

    public required string Plate { get; set; }

    public string? Vin { get; set; }

    public string? EngineNumber { get; set; }

    public string? ChassisNumber { get; set; }

    public required int ModelYear { get; set; }

    public string? Color { get; set; }

    public int? DisplacementCc { get; set; }

    /// <summary>Buyer sheet alias of <see cref="DisplacementCc"/>; wins when both are sent (design B-12).</summary>
    public int? EngineCc { get; set; }

    /// <summary>Buyer sheet: <c>manual</c> or <c>automatic</c>. Null keeps the current value; empty clears it.</summary>
    public string? Transmission { get; set; }

    /// <summary>Buyer sheet: previous owners count. Null keeps the current value.</summary>
    public int? PreviousOwnersCount { get; set; }

    /// <summary>Buyer sheet: GNV conversion. Null keeps the current value.</summary>
    public bool? HasGnv { get; set; }

    /// <summary>Optional: defaults to Gasolina on create and keeps the current value on update.</summary>
    public string? FuelType { get; set; }

    public decimal? Capacity { get; set; }

    public Guid? RegistrationCityId { get; set; }

    public DateOnly? RegistrationDate { get; set; }

    public int CurrentOdometer { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public decimal? PurchasePriceAmount { get; set; }

    public string? PurchasePriceCurrency { get; set; }
}
