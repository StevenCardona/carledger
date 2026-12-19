using CarLedger.WebServices.Application.Reference.Models;

namespace CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;

public sealed class ListReferenceRulesOutput
{
    public required IReadOnlyList<RegulatoryRuleItem> Items { get; init; }
}
