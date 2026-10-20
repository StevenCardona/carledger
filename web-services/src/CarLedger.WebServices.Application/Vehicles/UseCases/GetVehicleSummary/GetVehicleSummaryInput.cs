namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public sealed class GetVehicleSummaryInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }

    public required DateOnly From { get; set; }

    public required DateOnly To { get; set; }
}
