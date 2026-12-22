using CarLedger.Models.Catalog;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Maintenance;

/// <summary>
/// One item of a vehicle's maintenance plan: a type with its interval in km, in months or both (KB §8.2).
/// </summary>
public class MaintenancePlanItem : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid MaintenanceTypeId { get; set; }

    public MaintenanceType? MaintenanceType { get; set; }

    public int? IntervalKm { get; set; }

    public int? IntervalMonths { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the last one was done, entered by the user when there is no record of it ("¿Cuándo fue el último?").
    /// </summary>
    public DateOnly? LastDoneDate { get; set; }

    /// <summary>
    /// The km of the last one, entered by the user with <see cref="LastDoneDate"/>.
    /// </summary>
    public int? LastDoneKm { get; set; }
}
