namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;

public sealed class GetVehicleAnnualCostInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
}
