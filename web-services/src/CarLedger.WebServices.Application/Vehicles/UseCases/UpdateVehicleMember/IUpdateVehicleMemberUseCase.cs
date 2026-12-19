using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleMember;

public interface IUpdateVehicleMemberUseCase
{
    Task<Result<UpdateVehicleMemberOutput>> ExecuteAsync(
        UpdateVehicleMemberInput input,
        CancellationToken cancellationToken);
}
