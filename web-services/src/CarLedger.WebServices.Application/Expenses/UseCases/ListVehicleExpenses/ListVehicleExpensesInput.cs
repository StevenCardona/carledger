namespace CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;

public sealed class ListVehicleExpensesInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }

    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }
}
