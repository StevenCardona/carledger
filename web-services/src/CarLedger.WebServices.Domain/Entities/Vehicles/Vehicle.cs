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

    public Guid? MakeId { get; set; }

    public VehicleMake? Make { get; set; }

    public Guid? ModelId { get; set; }

    public VehicleModel? Model { get; set; }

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

    public ICollection<VehicleOwnership> Ownerships { get; set; } = new List<VehicleOwnership>();

    public ICollection<VehicleActivity> Activities { get; set; } = new List<VehicleActivity>();
}

