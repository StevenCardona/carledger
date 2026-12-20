using CarLedger.Models.People;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Movements;

/// <summary>
/// A one-off income of a vehicle: takings of the day, a trip or freight, a rental, something else (KB §7.3).
/// What repeats is a <see cref="FixedQuota"/>.
/// </summary>
public class Income : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public IncomeType Type { get; set; }

    public decimal Amount { get; set; }

    public DateOnly Date { get; set; }

    public DateOnly? RentedFrom { get; set; }

    public DateOnly? RentedTo { get; set; }

    /// <summary>
    /// The driver or client; the account's generic client when it is not worth registering one.
    /// </summary>
    public Guid? PersonId { get; set; }

    public Person? Person { get; set; }

    public int? Km { get; set; }

    public string? Note { get; set; }
}
