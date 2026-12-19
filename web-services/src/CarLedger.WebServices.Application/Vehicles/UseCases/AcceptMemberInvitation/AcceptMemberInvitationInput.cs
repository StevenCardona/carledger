namespace CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;

public sealed class AcceptMemberInvitationInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public required string Token { get; set; }
}
