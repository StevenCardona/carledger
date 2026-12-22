using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance.UseCases.GetMaintenancePlan;

/// <summary>
/// The vehicle's maintenance plan with what is left of each item ("te quedan 300 km, más o menos el 12 de marzo").
/// </summary>
public class GetMaintenancePlanUseCase(IReadOnlyRepository<Vehicle> vehicles, MaintenancePlanReader planReader)
{
    public async Task<Result<MaintenancePlanOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.Query()
            .FirstOrDefaultAsync(candidate => candidate.Id == vehicleId && candidate.UserId == actorId, cancellationToken);
        if (vehicle is null)
        {
            return Result<MaintenancePlanOutput>.Failure(VehicleErrors.NotFound());
        }

        MaintenancePlanOutput output = await planReader.ReadAsync(actorId, vehicle, cancellationToken);

        return Result<MaintenancePlanOutput>.Success(output);
    }
}
