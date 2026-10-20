namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;

public sealed class ListVehicleRecurringCostsInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
}
