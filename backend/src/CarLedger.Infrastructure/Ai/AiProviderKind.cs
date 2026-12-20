namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// Where the vision AI runs. Chosen in <c>Ai:Provider</c>; the user cannot change it.
/// </summary>
public enum AiProviderKind
{
    LmKit,
    OpenAi,
    Anthropic
}
