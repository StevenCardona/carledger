namespace CarLedger.WebServices.Infrastructure.Caching;

/// <summary>Optional Redis connection for cache-aside (F1-02).</summary>
public sealed class CacheOptions
{
    public const string SectionName = "Redis";

    /// <summary>StackExchange connection string. Empty disables Redis (PostgreSQL only).</summary>
    public string? Connection { get; set; }
}
