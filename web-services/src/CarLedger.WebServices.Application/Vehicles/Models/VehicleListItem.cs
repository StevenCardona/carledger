namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class VehicleListItem
{
    public required Guid Id { get; init; }

    public required string Plate { get; init; }

    public required string DisplayName { get; init; }

    public required int ModelYear { get; init; }

    public required string MakeName { get; init; }

    public required string ModelName { get; init; }

    public string? TrimName { get; init; }

    public required string ClassName { get; init; }

    public required string ClassGroup { get; init; }

    public required string Status { get; init; }

    public string? Color { get; init; }

    public string? FuelType { get; init; }

    public string? PhotoUrl { get; init; }

    public required int CurrentOdometer { get; init; }

    public VehicleActivityItem? CurrentActivity { get; init; }

    /// <summary>
    /// Pending reminders that are overdue or due within 60 days / 2.000 km.
    /// </summary>
    public int UpcomingReminderCount { get; init; }

    public required MonthSummaryItem MonthSummary { get; init; }
}
