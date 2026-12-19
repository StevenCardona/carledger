using System.Text.Json;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>
/// Redis cache-aside with <c>cl:{env}:</c> prefix. Failures log and return miss / no-op.
/// </summary>
public sealed class RedisCachePort(
    IConnectionMultiplexer multiplexer,
    IHostEnvironment hostEnvironment,
    ILogger<RedisCachePort> logger) : ICachePort
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string productKey, CancellationToken cancellationToken = default)
        where T : class
    {
        try
        {
            var value = await multiplexer.GetDatabase().StringGetAsync(FullKey(productKey));
            if (value.IsNullOrEmpty)
            {
                return null;
            }

            return JsonSerializer.Deserialize<T>((string)value!, SerializerOptions);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or JsonException)
        {
            logger.LogWarning(ex, "Redis GET failed for {ProductKey}", productKey);
            return null;
        }
    }

    public async Task SetAsync<T>(
        string productKey,
        T value,
        TimeSpan timeToLive,
        CancellationToken cancellationToken = default)
        where T : class
    {
        try
        {
            var payload = JsonSerializer.Serialize(value, SerializerOptions);
            await multiplexer.GetDatabase().StringSetAsync(FullKey(productKey), payload, timeToLive);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or JsonException)
        {
            logger.LogWarning(ex, "Redis SET failed for {ProductKey}", productKey);
        }
    }

    public async Task RemoveAsync(string productKey, CancellationToken cancellationToken = default)
    {
        try
        {
            await multiplexer.GetDatabase().KeyDeleteAsync(FullKey(productKey));
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            logger.LogWarning(ex, "Redis DEL failed for {ProductKey}", productKey);
        }
    }

    public async Task RemoveByPatternAsync(
        string productKeyPattern,
        CancellationToken cancellationToken = default)
    {
        var pattern = FullKey(productKeyPattern);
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
            logger.LogWarning(ex, "Redis pattern delete failed for {Pattern}", pattern);
        }
    }

    private string FullKey(string productKey)
    {
        var env = hostEnvironment.EnvironmentName.Trim().ToLowerInvariant();
        return $"cl:{env}:{productKey}";
    }
}
