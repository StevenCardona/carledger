namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;

public sealed class GetVehicleInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }
}
