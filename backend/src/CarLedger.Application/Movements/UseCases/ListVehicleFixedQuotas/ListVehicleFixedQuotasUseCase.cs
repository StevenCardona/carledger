using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.ListVehicleFixedQuotas;

/// <summary>
/// The vehicle's fixed quotas with their balances: current ones first, then ended ones (their debt stays visible).
/// </summary>
public class ListVehicleFixedQuotasUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    FixedQuotaReader quotaReader)
{
    public async Task<Result<IReadOnlyList<FixedQuotaOutput>>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<IReadOnlyList<FixedQuotaOutput>>.Failure(VehicleErrors.NotFound());
        }

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => quota.VehicleId == vehicleId),
            cancellationToken);

        List<FixedQuotaOutput> output = quotas
            .Select(FixedQuotaReader.ToOutput)
            .OrderBy(quota => quota.Status == QuotaStatus.Ended)
            .ThenBy(quota => quota.StartDate)
            .ToList();

        return Result<IReadOnlyList<FixedQuotaOutput>>.Success(output);
    }
}
