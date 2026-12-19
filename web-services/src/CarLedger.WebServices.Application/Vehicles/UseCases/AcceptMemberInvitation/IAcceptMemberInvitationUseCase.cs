using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;

public interface IAcceptMemberInvitationUseCase
{
    Task<Result<AcceptMemberInvitationOutput>> ExecuteAsync(
        AcceptMemberInvitationInput input,
        CancellationToken cancellationToken);
}
