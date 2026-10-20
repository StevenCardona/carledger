using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>Fails fast when local storage tokens are misconfigured.</summary>
public static class StorageStartupGuard
{
    public static void EnsureValid(IOptions<StorageOptions> options, IHostEnvironment environment)
    {
        var storage = options.Value;
        var provider = storage.Provider?.Trim().ToLowerInvariant() ?? StorageProviders.Local;
        if (provider != StorageProviders.Local)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(storage.Local.TokenSigningKey))
        {
            return;
        }

        throw new InvalidOperationException(
            "Storage:Local:TokenSigningKey is required when Storage:Provider is 'local'. "
            + "Set a strong secret via configuration or environment (Storage__Local__TokenSigningKey). "
            + $"Environment: {environment.EnvironmentName}.");
    }
}
