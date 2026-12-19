namespace CarLedger.WebServices.Application.VehicleEvents.Models;

/// <summary>Important history event of a vehicle (design B-06).</summary>
public sealed class VehicleEventItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required string Type { get; init; }

    public required DateOnly EventDate { get; init; }

    public required string Title { get; init; }

    public string? Description { get; init; }

    public int? OdometerKm { get; init; }

    public Guid? ExpenseId { get; init; }
}