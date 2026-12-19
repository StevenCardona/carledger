namespace CarLedger.WebServices.Application.IncomeSchedules.Models;

/// <summary>Recurring income template projection (design B-07).</summary>
public sealed class IncomeScheduleItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public string? Description { get; init; }

    public required string Frequency { get; init; }

    public required bool IncludeSundays { get; init; }

    public required DateOnly StartsOn { get; init; }

    public DateOnly? EndsOn { get; init; }

    public DateOnly? LastGeneratedOn { get; init; }

    public required string Status { get; init; }
}