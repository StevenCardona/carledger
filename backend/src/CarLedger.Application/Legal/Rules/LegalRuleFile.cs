using System.Text.Json.Serialization;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// The content of one rules file: <c>national.json</c>, <c>departments/&lt;DANE&gt;.json</c> or <c>municipalities/&lt;DANE&gt;.json</c>.
/// </summary>
public class LegalRuleFile
{
    [JsonPropertyName("$schema")]
    public string? Schema { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<LegalRule> Rules { get; set; } = [];
}
