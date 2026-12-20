namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// One call to the model that must answer with JSON matching <c>JsonSchema</c>. The document pictures travel
/// in <c>Images</c>, never inside the text. <c>Operation</c> is a short name for logs (for example
/// <c>ReadRegistrationCard</c>); <c>TimeoutSeconds</c> is how long the call (including waiting for the GPU)
/// waits before giving up.
/// </summary>
public sealed record AiJsonRequest(
    string Operation,
    string SystemPrompt,
    string UserInstruction,
    IReadOnlyList<AiImage> Images,
    string JsonSchema,
    int MaxOutputTokens,
    int TimeoutSeconds);
