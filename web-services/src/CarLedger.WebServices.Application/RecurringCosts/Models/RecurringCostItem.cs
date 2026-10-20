namespace CarLedger.WebServices.Application.RecurringCosts.Models;

public sealed class RecurringCostItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string Category { get; init; }

    public required decimal EstimatedAmount { get; init; }

    public required string Currency { get; init; }

    public required DateOnly DueDate { get; init; }

    public required string Frequency { get; init; }
}
