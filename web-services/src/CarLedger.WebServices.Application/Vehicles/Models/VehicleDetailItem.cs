namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class VehicleDetailItem
{
    public required Guid Id { get; init; }

    public Guid? TrimId { get; init; }

    public Guid? MakeId { get; init; }

    public Guid? ModelId { get; init; }

    public required Guid VehicleClassId { get; init; }

    public required Guid ServiceTypeId { get; init; }

    public required string Plate { get; init; }

    public required string DisplayName { get; init; }

    public required string MakeName { get; init; }

    public required string ModelName { get; init; }

    public string? TrimName { get; init; }

    /// <summary><c>personal</c> or <c>work</c> (current activity, design §6.6).</summary>
    public string Use { get; init; } = "personal";

    /// <summary>Free-text make when it is not in the catalog.</summary>
    public string? CustomMake { get; init; }

    /// <summary>Free-text model when it is not in the catalog.</summary>
    public string? CustomModel { get; init; }

    /// <summary>Set when the user dismissed the "Completa tu ficha" card.</summary>
    public DateTimeOffset? ProfileCardDismissedAt { get; init; }

    public string? Vin { get; init; }

    public string? EngineNumber { get; init; }

    public string? ChassisNumber { get; init; }

    public required int ModelYear { get; init; }

    public string? Color { get; init; }

    public int? DisplacementCc { get; init; }

    /// <summary>Buyer sheet engine size in cc (same value as <see cref="DisplacementCc"/>, design B-12).</summary>
    public int? EngineCc { get; init; }

    /// <summary>Buyer sheet: <c>manual</c> or <c>automatic</c> (design B-12).</summary>
    public string? Transmission { get; init; }

    /// <summary>Buyer sheet: previous owners count (design B-12).</summary>
    public int? PreviousOwnersCount { get; init; }

    /// <summary>Buyer sheet: vehicle has a GNV conversion (design B-12).</summary>
    public bool HasGnv { get; init; }

    public string? FuelType { get; init; }

    public string? PhotoUrl { get; init; }

    public decimal? Capacity { get; init; }

    public Guid? RegistrationCityId { get; init; }

    public DateOnly? RegistrationDate { get; init; }

    public required int CurrentOdometer { get; init; }

    public DateOnly? PurchaseDate { get; init; }

    public decimal? PurchasePriceAmount { get; init; }

    public string? PurchasePriceCurrency { get; init; }

    public required string Status { get; init; }

    public required string VerificationStatus { get; init; }

    public VehicleActivityItem? CurrentActivity { get; init; }

    public VehicleOwnershipItem? ActiveOwnership { get; init; }

    public MonthSummaryItem? MonthSummary { get; init; }
}
