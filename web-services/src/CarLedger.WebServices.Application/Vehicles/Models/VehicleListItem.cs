using CarLedger.WebServices.Application.PendingItems.Models;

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

    /// <summary><c>personal</c> or <c>work</c> (current activity, design §6.6).</summary>
    public string Use { get; init; } = "personal";

    /// <summary>Caller's role on the vehicle (design B-01): owner|admin|collaborator|viewer.</summary>
    public string MyRole { get; init; } = "owner";

    /// <summary>
    /// Pending items that are overdue or due soon (design UX-05 urgency).
    /// </summary>
    public int UpcomingPendingCount { get; init; }

    /// <summary>Most urgent pending item of the vehicle (design VL-01); null when none.</summary>
    public PendingItemItem? NextPending { get; init; }

    public required MonthSummaryItem MonthSummary { get; init; }
}
