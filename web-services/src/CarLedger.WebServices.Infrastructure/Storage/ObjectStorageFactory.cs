using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Storage;

/// <summary>Creates the <see cref="IObjectStorage"/> implementation selected by settings.</summary>
public static class ObjectStorageFactory
{
    public static IObjectStorage Create(IServiceProvider services)
    {
        var options = services.GetRequiredService<IOptions<StorageOptions>>().Value;
        var provider = (options.Provider ?? string.Empty).Trim().ToLowerInvariant();

        return provider switch
        {
            StorageProviders.Local or "" => ActivatorUtilities.CreateInstance<LocalObjectStorage>(services),
            StorageProviders.Azure => ActivatorUtilities.CreateInstance<AzureBlobObjectStorage>(services),
            StorageProviders.Aws => ActivatorUtilities.CreateInstance<AwsS3ObjectStorage>(services),
            _ => throw new InvalidOperationException(
                $"Storage:Provider '{options.Provider}' is not supported. Use local, azure, or aws.")
        };
    }
}
