using CarLedger.Models.Catalog;
using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Vehicles;

/// <summary>
/// A vehicle of the account. It only becomes <see cref="VehicleStatus.Active"/> when its registration card was
/// read and the data matches it (KB §5.2). The card data changes only with a new verified card (KB §4.6).
/// </summary>
public class Vehicle : AuditableEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public string Plate { get; set; } = string.Empty;

    public VehicleType Type { get; set; }

    /// <summary>
    /// Class as printed on the card (RUNT), for example "MOTOCICLETA".
    /// </summary>
    public string RuntClass { get; set; } = string.Empty;

    public ServiceType Service { get; set; }

    public VehicleStatus Status { get; set; } = VehicleStatus.Draft;

    /// <summary>
    /// Catalog make and line when found; <see cref="MakeName"/> and <see cref="LineName"/> always hold the text.
    /// </summary>
    public Guid? MakeId { get; set; }

    public VehicleMake? Make { get; set; }

    public Guid? ModelId { get; set; }

    public VehicleModel? Model { get; set; }

    public string MakeName { get; set; } = string.Empty;

    public string LineName { get; set; } = string.Empty;

    public int Year { get; set; }

    public Guid RegistrationMunicipalityId { get; set; }

    public Municipality? RegistrationMunicipality { get; set; }

    public DateOnly? RegistrationDate { get; set; }

    public FuelType Fuel { get; set; } = FuelType.Gasoline;

    public int? DisplacementCc { get; set; }

    public string? Color { get; set; }

    public string? BodyType { get; set; }

    /// <summary>
    /// Passengers or kilograms, as the card prints it.
    /// </summary>
    public int? Capacity { get; set; }

    public int? Axles { get; set; }

    public string? Vin { get; set; }

    public string? EngineNumber { get; set; }

    public string? ChassisNumber { get; set; }

    public string? SerialNumber { get; set; }

    public string? TransitLicenceNumber { get; set; }

    public string? TransitAuthority { get; set; }

    /// <summary>
    /// The answer to "¿Está a tu nombre?"; null until asked.
    /// </summary>
    public bool? IsInUserName { get; set; }

    /// <summary>
    /// Owner printed on the card; encrypted in the database.
    /// </summary>
    public string? OwnerName { get; set; }

    /// <summary>
    /// Encrypted in the database.
    /// </summary>
    public string? OwnerDocumentNumber { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    public decimal? PurchasePrice { get; set; }

    /// <summary>
    /// Avalúo: the base of the vehicle tax, from the tax bill.
    /// </summary>
    public decimal? TaxAppraisal { get; set; }

    public DateOnly? SoldOn { get; set; }

    public decimal? SalePrice { get; set; }

    public List<VehiclePhoto> Photos { get; set; } = [];

    public List<VehicleModality> Modalities { get; set; } = [];
}
