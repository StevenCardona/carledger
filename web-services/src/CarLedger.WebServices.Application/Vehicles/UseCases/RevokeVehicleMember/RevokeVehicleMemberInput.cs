namespace CarLedger.WebServices.Application.Vehicles.UseCases.RevokeVehicleMember;

public sealed class RevokeVehicleMemberInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }

    public Guid MemberId { get; set; }
}
