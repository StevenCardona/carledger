using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>
/// Registered vehicle owned through vehicle_ownerships.
/// </summary>
public sealed class Vehicle : AuditableEntity
{
    public Guid? TrimId { get; set; }

    public VehicleTrim? Trim { get; set; }

    /// <summary>Catalog make; null only when <see cref="CustomMake"/> is used.</summary>
    public Guid? MakeId { get; set; }

    public VehicleMake? Make { get; set; }

    /// <summary>Catalog model; null only when <see cref="CustomModel"/> is used.</summary>
    public Guid? ModelId { get; set; }

    public VehicleModel? Model { get; set; }

    /// <summary>Free-text make when the catalog has no match (varchar 60).</summary>
    public string? CustomMake { get; set; }

    /// <summary>Free-text model when the catalog has no match (varchar 60).</summary>
    public string? CustomModel { get; set; }

    public Guid VehicleClassId { get; set; }

    public VehicleClass? VehicleClass { get; set; }

    public Guid ServiceTypeId { get; set; }

    public VehicleServiceType? ServiceType { get; set; }

    public string Plate { get; set; } = string.Empty;

    public string? Vin { get; set; }

    public string? EngineNumber { get; set; }

    public string? ChassisNumber { get; set; }

    public int ModelYear { get; set; }

    public string? Color { get; set; }

    public int? DisplacementCc { get; set; }

    /// <summary>Buyer sheet: <c>manual</c> or <c>automatic</c> (design B-12).</summary>
    public string? Transmission { get; set; }

    /// <summary>Buyer sheet: previous owners count (design B-12).</summary>
    public int? PreviousOwnersCount { get; set; }

    /// <summary>Buyer sheet: vehicle has GNV conversion (design B-12).</summary>
    public bool HasGnv { get; set; }

    public string? FuelType { get; set; }

    public decimal? Capacity { get; set; }

    public Guid? RegistrationCityId { get; set; }

    public City? RegistrationCity { get; set; }

    public DateOnly? RegistrationDate { get; set; }

    public int CurrentOdometer { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public Money? PurchasePrice { get; set; }

    public string Status { get; set; } = VehicleStatuses.Active;

    public string VerificationStatus { get; set; } = VerificationStatuses.Unverified;

    /// <summary>sold, no_longer or mistake; set when the vehicle is removed.</summary>
    public string? RemovalReason { get; set; }

    /// <summary>When the user dismissed the "Completa tu ficha" card.</summary>
    public DateTimeOffset? ProfileCardDismissedAt { get; set; }

    public ICollection<VehicleOwnership> Ownerships { get; set; } = new List<VehicleOwnership>();

    public ICollection<VehicleActivity> Activities { get; set; } = new List<VehicleActivity>();
}
