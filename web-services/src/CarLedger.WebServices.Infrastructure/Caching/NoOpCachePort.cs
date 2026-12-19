using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>Fail-open cache when Redis is not configured.</summary>
public sealed class NoOpCachePort : ICachePort
{
    public Task<T?> GetAsync<T>(string productKey, CancellationToken cancellationToken = default)
        where T : class =>
        Task.FromResult<T?>(null);

    public Task SetAsync<T>(
        string productKey,
        T value,
        TimeSpan timeToLive,
        CancellationToken cancellationToken = default)
        where T : class =>
        Task.CompletedTask;

    public Task RemoveAsync(string productKey, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public Task RemoveByPatternAsync(
        string productKeyPattern,
        CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
