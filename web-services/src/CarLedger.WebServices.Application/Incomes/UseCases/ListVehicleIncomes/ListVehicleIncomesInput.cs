namespace CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;

public sealed class ListVehicleIncomesInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }

    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }
}
