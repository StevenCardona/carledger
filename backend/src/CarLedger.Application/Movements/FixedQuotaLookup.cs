using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements;

/// <summary>
/// The tracked fixed quota of one of the user's vehicles, or null (a quota of another account is a 404).
/// </summary>
public static class FixedQuotaLookup
{
    public static async Task<FixedQuota?> FindOwnAsync(
        IRepository<FixedQuota> fixedQuotas,
        IReadOnlyRepository<Vehicle> vehicles,
        Guid actorId,
        Guid quotaId,
        CancellationToken cancellationToken)
    {
        FixedQuota? quota = await fixedQuotas.GetByIdAsync(quotaId, cancellationToken);
        if (quota is null)
        {
            return null;
        }

        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == quota.VehicleId && vehicle.UserId == actorId,
            cancellationToken);

        return isOwnVehicle ? quota : null;
    }
}
