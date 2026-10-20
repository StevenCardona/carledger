using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>
/// Deletes Redis keys matching <c>cl:{env}:vehicle-summary:{vehicleId}:*</c>.
/// </summary>
public sealed class RedisVehicleSummaryCache(
    IConnectionMultiplexer multiplexer,
    IHostEnvironment hostEnvironment,
    ILogger<RedisVehicleSummaryCache> logger) : IVehicleSummaryCache
{
    public async Task InvalidateAsync(Guid vehicleId, CancellationToken cancellationToken = default)
    {
        var env = hostEnvironment.EnvironmentName.Trim().ToLowerInvariant();
        var pattern = $"cl:{env}:vehicle-summary:{vehicleId:D}:*";

        try
        {
            foreach (var endpoint in multiplexer.GetEndPoints())
            {
                var server = multiplexer.GetServer(endpoint);
                if (!server.IsConnected || server.IsReplica)
                {
                    continue;
                }

                await foreach (var key in server.KeysAsync(pattern: pattern)
                    .WithCancellation(cancellationToken))
                {
                    await multiplexer.GetDatabase().KeyDeleteAsync(key);
                }
            }
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            logger.LogWarning(
                ex,
                "Failed to invalidate vehicle-summary cache for {VehicleId}",
                vehicleId);
        }
    }
}
