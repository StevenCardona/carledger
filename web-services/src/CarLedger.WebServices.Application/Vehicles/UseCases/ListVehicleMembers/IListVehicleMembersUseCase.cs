using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;

public interface IListVehicleMembersUseCase
{
    Task<Result<ListVehicleMembersOutput>> ExecuteAsync(
        ListVehicleMembersInput input,
        CancellationToken cancellationToken);
}
