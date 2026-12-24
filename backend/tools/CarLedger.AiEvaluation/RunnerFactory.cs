using CarLedger.Application.People;
using CarLedger.Application.Profile;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Vehicles;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Ai.Anthropic;
using CarLedger.Infrastructure.Ai.LmKit;
using CarLedger.Infrastructure.Ai.OpenAi;
using Microsoft.Extensions.Logging;

namespace CarLedger.AiEvaluation;

/// <summary>
/// Builds the provider and the three readers for one run, the same way the API will build them.
/// </summary>
public static class RunnerFactory
{
    public static DocumentReadingRunner Create(
        AiSettings aiSettings,
        PromptSettings promptSettings,
        ILoggerFactory loggerFactory,
        out IDisposable? modelToDispose)
    {
        modelToDispose = null;
        IAiProvider provider;

        switch (aiSettings.Provider)
        {
            case AiProviderKind.LmKit:
                LmKitModel lmKitModel = new(aiSettings, loggerFactory.CreateLogger<LmKitModel>());
                modelToDispose = lmKitModel;
                provider = new LmKitAiProvider(lmKitModel, aiSettings);
                break;
            case AiProviderKind.OpenAi:
                provider = new OpenAiAiProvider(aiSettings);
                break;
            case AiProviderKind.Anthropic:
                provider = new AnthropicAiProvider(aiSettings);
                break;
            default:
                throw new NotSupportedException($"Unknown provider '{aiSettings.Provider}'.");
        }

        AiJson aiJson = new(provider, aiSettings, loggerFactory.CreateLogger<AiJson>());

        return new DocumentReadingRunner(
            new RegistrationCardReader(aiJson, aiSettings, promptSettings),
            new IdentityCardReader(aiJson, aiSettings, promptSettings),
            new DrivingLicenceReader(aiJson, aiSettings, promptSettings));
    }
}
