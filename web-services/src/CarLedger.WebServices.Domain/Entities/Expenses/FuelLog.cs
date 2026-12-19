using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Expenses;

/// <summary>
/// Fuel fill-up details linked 1:1 to a fuel expense.
/// </summary>
public sealed class FuelLog : VehicleEventEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid ExpenseId { get; set; }

    public Expense? Expense { get; set; }

    public decimal Gallons { get; set; }

    public Money PricePerGallon { get; set; } = new(0);

    public bool IsFullTank { get; set; }

    public string FuelType { get; set; } = string.Empty;

    public Guid? StationProviderId { get; set; }

    public Provider? StationProvider { get; set; }

    public Guid? CreatedByUserId { get; set; }
}

