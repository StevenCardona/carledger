namespace CarLedger.WebServices.Application.MaintenancePlans.Models;

/// <summary>Interval item of a maintenance plan, exposed as a suggestion for a vehicle (design B-09).</summary>
public sealed class MaintenanceSuggestionItem
{
    public required Guid PlanItemId { get; init; }

    public required string ConceptCode { get; init; }

    public required string Label { get; init; }

    public int? IntervalKm { get; init; }

    public int? IntervalMonths { get; init; }

    public string? Notes { get; init; }
}
