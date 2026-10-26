namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Cache-aside store (Redis). Product keys only; the adapter prefixes <c>cl:{env}:</c>.
/// Failures are swallowed by the adapter so callers fall back to PostgreSQL.
/// </summary>
public interface ICachePort
{
    /// <summary>Returns the cached value, or null on miss / Redis unavailable.</summary>
    Task<T?> GetAsync<T>(string productKey, CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>Stores a value with a TTL. No-op when Redis is unavailable.</summary>
    Task SetAsync<T>(
        string productKey,
        T value,
        TimeSpan timeToLive,
        CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>Deletes one key. No-op when Redis is unavailable.</summary>
    Task RemoveAsync(string productKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes keys matching a product-key glob (e.g. <c>summary:{id}:*</c>).
    /// No-op when Redis is unavailable.
    /// </summary>
    Task RemoveByPatternAsync(
        string productKeyPattern,
        CancellationToken cancellationToken = default);
}
