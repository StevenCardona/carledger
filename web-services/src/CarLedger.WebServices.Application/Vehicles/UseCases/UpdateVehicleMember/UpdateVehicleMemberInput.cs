namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleMember;

public sealed class UpdateVehicleMemberInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }

    public Guid MemberId { get; set; }

    public required string Role { get; set; }
}
