using CarLedger.Application.Legal.Rules;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal.UseCases.ListObligationHelp;

/// <summary>
/// One document for the help page: what it is, who pays it, where the rule applies and its source.
/// </summary>
public record ObligationHelpOutput(
    string RuleId,
    ObligationType Type,
    JurisdictionLevel JurisdictionLevel,
    string JurisdictionName,
    string AppliesTo,
    string Help,
    string Source,
    string? SourceUrl);
