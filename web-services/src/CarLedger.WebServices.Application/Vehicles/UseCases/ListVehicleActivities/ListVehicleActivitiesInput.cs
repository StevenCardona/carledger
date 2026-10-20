namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;

public sealed class ListVehicleActivitiesInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }
}
