namespace CarLedger.WebServices.Application.Incomes.Models;

public sealed class IncomeItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required Guid ActivityId { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public required DateOnly Date { get; init; }

    public required string Period { get; init; }

    public string? Description { get; init; }

    public int? Odometer { get; init; }
}
