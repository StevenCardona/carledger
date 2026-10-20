using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Domain.Entities.Operations;

/// <summary>
/// Estimated recurring cost (SOAT, tax, insurance, etc.).
/// </summary>
public sealed class RecurringCost : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    /// <summary>
    /// soat, technical_inspection, tax, insurance, other.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    public Money EstimatedAmount { get; set; } = new(0);

    public DateOnly DueDate { get; set; }

    public string Frequency { get; set; } = string.Empty;
}

