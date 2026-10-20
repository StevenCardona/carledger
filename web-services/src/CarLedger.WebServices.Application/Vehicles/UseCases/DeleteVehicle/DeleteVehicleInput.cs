namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public sealed class DeleteVehicleInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }
}
