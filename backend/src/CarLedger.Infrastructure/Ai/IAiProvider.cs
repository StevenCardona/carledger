namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// The configured vision AI (LM-Kit, OpenAI or Anthropic). A provider only knows how to get schema-constrained JSON
/// from its model; prompts, parsing, validation and retries live above it and are the same for every provider.
/// </summary>
public interface IAiProvider
{
    AiProviderKind Kind { get; }

    string Model { get; }

    /// <summary>
    /// Returns the model's raw JSON text. Throws <see cref="AiUnavailableException"/> when the provider fails.
    /// </summary>
    Task<string> CompleteJsonAsync(AiJsonRequest request, CancellationToken cancellationToken);
}
