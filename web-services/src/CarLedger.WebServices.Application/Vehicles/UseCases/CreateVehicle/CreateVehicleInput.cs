namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public sealed class CreateVehicleInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid? TrimId { get; set; }

    public required Guid MakeId { get; set; }

    public required Guid ModelId { get; set; }

    public required Guid VehicleClassId { get; set; }

    public required Guid ServiceTypeId { get; set; }

    public required string Plate { get; set; }

    public string? Vin { get; set; }

    public string? EngineNumber { get; set; }

    public string? ChassisNumber { get; set; }

    public required int ModelYear { get; set; }

    public string? Color { get; set; }

    public int? DisplacementCc { get; set; }

    public required string FuelType { get; set; }

    public decimal? Capacity { get; set; }

    public Guid? RegistrationCityId { get; set; }

    public DateOnly? RegistrationDate { get; set; }

    public int CurrentOdometer { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public decimal? PurchasePriceAmount { get; set; }

    public string? PurchasePriceCurrency { get; set; }

    public required CreateVehicleActivityInput Activity { get; set; }
}
