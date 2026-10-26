using CarLedger.WebServices.Application.Vehicles.Access.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;

public sealed class AcceptMemberInvitationOutput
{
    public required VehicleMemberItem Member { get; init; }
}
