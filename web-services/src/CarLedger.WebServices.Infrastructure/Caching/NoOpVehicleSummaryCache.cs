using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>No-op summary/dashboard invalidation when Redis is not configured.</summary>
public sealed class NoOpVehicleSummaryCache : IVehicleSummaryCache
{
    public Task InvalidateAsync(
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
