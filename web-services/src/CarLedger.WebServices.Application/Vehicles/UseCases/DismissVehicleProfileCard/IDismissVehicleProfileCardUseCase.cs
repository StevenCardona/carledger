using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DismissVehicleProfileCard;

public interface IDismissVehicleProfileCardUseCase
{
    Task<Result<DismissVehicleProfileCardOutput>> ExecuteAsync(
        DismissVehicleProfileCardInput input,
        CancellationToken cancellationToken);
}
