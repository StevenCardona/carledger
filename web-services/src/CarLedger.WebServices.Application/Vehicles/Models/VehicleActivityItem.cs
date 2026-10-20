namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class VehicleActivityItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string ActivityType { get; init; }

    public string? PlatformOrClient { get; init; }

    public required DateOnly StartedOn { get; init; }

    public DateOnly? EndedOn { get; init; }
}
