using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.People;

/// <summary>
/// A person assigned to a vehicle from a date. An empty <see cref="ValidTo"/> means current (KB §9).
/// </summary>
public class DriverAssignment : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid PersonId { get; set; }

    public Person? Person { get; set; }

    public AssignmentRole Role { get; set; }

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public string? Note { get; set; }
}
