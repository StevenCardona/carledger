using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>No-op summary cache when Redis is not configured.</summary>
public sealed class NoOpVehicleSummaryCache : IVehicleSummaryCache
{
    public Task InvalidateAsync(Guid vehicleId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
