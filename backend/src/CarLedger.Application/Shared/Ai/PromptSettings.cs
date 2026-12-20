namespace CarLedger.Application.Shared.Ai;

/// <summary>
/// Section <c>Prompts</c> of prompts.json. <see cref="Version"/> is stored with every AI result, so results
/// stay comparable when a prompt changes.
/// </summary>
public sealed class PromptSettings
{
    public string Version { get; set; } = string.Empty;

    public PromptTemplate ReadRegistrationCard { get; set; } = new();

    public PromptTemplate ReadIdentityCard { get; set; } = new();

    public PromptTemplate ReadDrivingLicence { get; set; } = new();
}
