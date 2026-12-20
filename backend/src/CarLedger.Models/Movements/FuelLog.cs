using CarLedger.Models.People;
using CarLedger.Models.Shared;
using CarLedger.Models.Vehicles;

namespace CarLedger.Models.Movements;

/// <summary>
/// A refuel. Fuel only enters the books through fuel logs, never as an expense (D-03). Consumption is computed
/// between consecutive full tanks (KB §10).
/// </summary>
public class FuelLog : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public DateOnly Date { get; set; }

    public int Km { get; set; }

    public decimal Amount { get; set; }

    public decimal Quantity { get; set; }

    public FuelUnit Unit { get; set; }

    public bool IsFullTank { get; set; } = true;

    public string? Station { get; set; }

    public Guid? PersonId { get; set; }

    public Person? Person { get; set; }
}
