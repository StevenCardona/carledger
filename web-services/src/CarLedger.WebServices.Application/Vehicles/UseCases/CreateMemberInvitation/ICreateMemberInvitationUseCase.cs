using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;

public interface ICreateMemberInvitationUseCase
{
    Task<Result<CreateMemberInvitationOutput>> ExecuteAsync(
        CreateMemberInvitationInput input,
        CancellationToken cancellationToken);
}
