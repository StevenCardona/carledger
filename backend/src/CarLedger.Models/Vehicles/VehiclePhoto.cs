using CarLedger.Models.Shared;

namespace CarLedger.Models.Vehicles;

/// <summary>
/// A photo of the vehicle: up to 5 per vehicle, one is the cover (D-33, checked by the use case).
/// The file is encrypted and only the account owner downloads it.
/// </summary>
public class VehiclePhoto : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public string FileKey { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public int SortOrder { get; set; }

    public bool IsCover { get; set; }
}
