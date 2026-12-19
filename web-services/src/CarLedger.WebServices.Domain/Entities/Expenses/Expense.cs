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

    /// <summary>
    /// One of the seven expense concepts (design §6.3). Null for fuel and for legacy documents rows.
    /// </summary>
    public string? ConceptCode { get; set; }

    public Money Amount { get; set; } = new(0);

    public string? Description { get; set; }

    public string? ProviderName { get; set; }

    public Guid? ProviderId { get; set; }

    public Provider? Provider { get; set; }

    /// <summary>Private 1–5 rating of the provider (design B-03).</summary>
    public short? Rating { get; set; }

    public string? RatingNote { get; set; }

    /// <summary>Linked insurance policy when the expense pays a premium (design B-05).</summary>
    public Guid? PolicyId { get; set; }

    public InsurancePolicy? Policy { get; set; }

    /// <summary>True when a maintenance/repair expense was due to a failure (design B-10).</summary>
    public bool IsCorrective { get; set; }

    public Guid? CreatedByUserId { get; set; }

    public string? PaymentMethod { get; set; }

    public Guid? AttachmentId { get; set; }

    public Attachment? Attachment { get; set; }

    public MaintenanceRecord? MaintenanceRecord { get; set; }

    public FuelLog? FuelLog { get; set; }
}
