using System.Text.Json.Serialization;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// One legal rule from a <c>rules/</c> file (KB §6.2): which document, for which vehicles, its effect, how long it is in force and its source.
/// </summary>
public class LegalRule
{
    public string Id { get; set; } = string.Empty;

    public ObligationType Obligation { get; set; }

    public LegalRuleFilters Filters { get; set; } = new();

    public LegalRuleEffect Effect { get; set; } = new();

    public DateOnly? ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public string Source { get; set; } = string.Empty;

    public string? SourceUrl { get; set; }

    public DateOnly? VerifiedOn { get; set; }

    /// <summary>
    /// Plain-Spanish "who pays it", for the help page.
    /// </summary>
    public string AppliesTo { get; set; } = string.Empty;

    /// <summary>
    /// Plain-Spanish help: what it is, how often, what happens without it.
    /// </summary>
    public string Help { get; set; } = string.Empty;

    /// <summary>
    /// Set by the loader from the file the rule comes from.
    /// </summary>
    [JsonIgnore]
    public LegalJurisdiction Jurisdiction { get; set; } = new();

    public bool IsInForceOn(DateOnly date)
    {
        bool hasStarted = ValidFrom is null || ValidFrom <= date;
        bool hasEnded = ValidTo is not null && ValidTo < date;

        return hasStarted && !hasEnded;
    }
}
