using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.RevokeVehicleMember;

public interface IRevokeVehicleMemberUseCase
{
    Task<Result<RevokeVehicleMemberOutput>> ExecuteAsync(
        RevokeVehicleMemberInput input,
        CancellationToken cancellationToken);
}
