namespace CarLedger.WebServices.Application.FuelLogs.Models;

public sealed class FuelLogItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required Guid ExpenseId { get; init; }

    public required DateOnly Date { get; init; }

    public required int Odometer { get; init; }

    public required decimal Gallons { get; init; }

    public required decimal PricePerGallon { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public required bool IsFullTank { get; init; }

    public required string FuelType { get; init; }

    public Guid? StationProviderId { get; init; }
}
