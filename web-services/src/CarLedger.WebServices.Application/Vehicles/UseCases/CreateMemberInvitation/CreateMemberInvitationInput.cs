namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;

public sealed class CreateMemberInvitationInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }

    public required string Role { get; set; }
}
