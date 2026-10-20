using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public interface IChangeVehicleActivityUseCase
{
    Task<Result<ChangeVehicleActivityOutput>> ExecuteAsync(
        ChangeVehicleActivityInput input,
        CancellationToken cancellationToken);
}
