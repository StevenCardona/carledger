namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;

public sealed class CreateMemberInvitationOutput
{
    public required Guid MemberId { get; init; }

    public required string InviteToken { get; init; }

    public required string InviteUrl { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }
}
