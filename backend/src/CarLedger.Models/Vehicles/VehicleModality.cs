using CarLedger.Models.Shared;

namespace CarLedger.Models.Vehicles;

/// <summary>
/// What the vehicle is used for, from a date. A change closes the current row and adds another, so the
/// history keeps the previous modality (KB §4.2).
/// </summary>
public class VehicleModality : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Modality Modality { get; set; }

    public ModalityDetails Details { get; set; } = new();

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }
}
