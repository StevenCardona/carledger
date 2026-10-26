namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;

public sealed class ListVehicleMembersInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
}
