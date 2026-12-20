using CarLedger.Database.Shared.Security;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Ai.Anthropic;
using CarLedger.Infrastructure.Ai.LmKit;
using CarLedger.Infrastructure.Ai.OpenAi;
using CarLedger.Infrastructure.Files;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CarLedger.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the AI provider chosen in <c>Ai:Provider</c> and the file storage. The local model is only loaded
    /// the first time something reads a document, not when the API starts.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, AiSettings aiSettings, string contentRootPath)
    {
        aiSettings.Validate();
        services.AddSingleton(aiSettings);

        switch (aiSettings.Provider)
        {
            case AiProviderKind.LmKit:
                services.AddSingleton<LmKitModel>();
                services.AddSingleton<IAiProvider, LmKitAiProvider>();
                break;
            case AiProviderKind.OpenAi:
                services.AddSingleton<IAiProvider, OpenAiAiProvider>();
                break;
            case AiProviderKind.Anthropic:
                services.AddSingleton<IAiProvider, AnthropicAiProvider>();
                break;
            default:
                throw new NotSupportedException($"Unknown AI provider '{aiSettings.Provider}'.");
        }

        services.AddSingleton(serviceProvider => new FileStorage(
            serviceProvider.GetRequiredService<DataProtector>(),
            serviceProvider.GetRequiredService<IOptions<FileStorageSettings>>(),
            contentRootPath));

        return services;
    }
}
