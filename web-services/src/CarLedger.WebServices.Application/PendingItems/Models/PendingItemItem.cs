namespace CarLedger.WebServices.Application.PendingItems.Models;

public sealed class PendingItemItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string VehiclePlate { get; init; }

    public required string VehicleName { get; init; }

    public required string ConceptCode { get; init; }

    /// <summary>Spanish label of the concept (e.g. "SOAT").</summary>
    public required string ConceptLabel { get; init; }

    public string? Title { get; init; }

    /// <summary>Title when present, otherwise the concept label.</summary>
    public required string DisplayTitle { get; init; }

    public DateOnly? DueDate { get; init; }

    public int? DueOdometerKm { get; init; }

    public int? RepeatEveryMonths { get; init; }

    public int? RepeatEveryKm { get; init; }

    public decimal? EstimatedAmount { get; init; }

    public required int NotifyDaysBefore { get; init; }

    public required int NotifyKmBefore { get; init; }

    public string? Notes { get; init; }

    public required string Status { get; init; }

    public DateTimeOffset? CompletedAt { get; init; }

    public Guid? CompletedExpenseId { get; init; }

    /// <summary><c>ok</c>, <c>due_soon</c> or <c>overdue</c>.</summary>
    public required string Urgency { get; init; }

    public int? RemainingDays { get; init; }

    public int? RemainingKm { get; init; }
}
