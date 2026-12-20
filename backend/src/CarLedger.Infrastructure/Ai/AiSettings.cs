namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// Configuration section <c>Ai</c> (appsettings.json). The API key comes only from <c>Ai__ApiKey</c> in .env.
/// </summary>
public sealed class AiSettings
{
    public AiProviderKind Provider { get; set; } = AiProviderKind.LmKit;

    /// <summary>
    /// LM-Kit catalog id (for example <c>qwen3-vl:2b</c>) or the cloud provider's model id.
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Required for OpenAi and Anthropic. Never logged.
    /// </summary>
    public string? ApiKey { get; set; }

    /// <summary>
    /// LM-Kit only: layers of the model on the GPU; empty means all. A model larger than the free video memory
    /// loads but then fails every answer, so on a 4 GB GPU part of it stays on the CPU.
    /// </summary>
    public int? GpuLayers { get; set; }

    public int RequestTimeoutSeconds { get; set; } = 120;

    /// <summary>
    /// Extra attempts when the model's JSON is unusable (invalid, or breaking a rule).
    /// </summary>
    public int JsonRetries { get; set; } = 2;

    public int MaxOutputTokens { get; set; } = 1200;

    /// <summary>
    /// Throws a clear startup error when the configuration cannot work.
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Model))
        {
            throw new InvalidOperationException("Missing configuration 'Ai:Model'.");
        }

        bool isCloudProvider = Provider is AiProviderKind.OpenAi or AiProviderKind.Anthropic;
        if (isCloudProvider && string.IsNullOrWhiteSpace(ApiKey))
        {
            throw new InvalidOperationException(
                $"Ai:Provider is '{Provider}' but no API key is set. Put Ai__ApiKey in .env, or use 'LmKit'.");
        }
    }
}
