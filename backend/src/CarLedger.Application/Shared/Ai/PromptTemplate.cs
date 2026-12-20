namespace CarLedger.Application.Shared.Ai;

/// <summary>
/// The text of one AI operation: the system prompt and the instruction that goes with the pictures.
/// </summary>
public sealed class PromptTemplate
{
    public string SystemPrompt { get; set; } = string.Empty;

    public string UserInstruction { get; set; } = string.Empty;
}
