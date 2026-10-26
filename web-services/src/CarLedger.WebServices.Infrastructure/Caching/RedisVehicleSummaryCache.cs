using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>
/// Invalidates F1-02 summary and dashboard keys after vehicle mutations.
/// </summary>
public sealed class RedisVehicleSummaryCache(ICachePort cache) : IVehicleSummaryCache
{
    public async Task InvalidateAsync(
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await cache.RemoveByPatternAsync($"summary:{vehicleId:D}:*", cancellationToken);
        await cache.RemoveByPatternAsync($"dashboard:{userId:D}:*", cancellationToken);
    }
}
