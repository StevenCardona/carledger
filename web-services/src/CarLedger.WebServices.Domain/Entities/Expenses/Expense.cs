using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Expenses;

/// <summary>
/// Monetary expense tied to a vehicle, category, date, and odometer.
/// </summary>
public sealed class Expense : VehicleEventEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public Guid CategoryId { get; set; }

    public ExpenseCategory? Category { get; set; }

    public Money Amount { get; set; } = new(0);

    public string? Description { get; set; }

    public string? ProviderName { get; set; }

    public string? PaymentMethod { get; set; }

    public Guid? AttachmentId { get; set; }

    public Attachment? Attachment { get; set; }

    public MaintenanceRecord? MaintenanceRecord { get; set; }

    public FuelLog? FuelLog { get; set; }
}

