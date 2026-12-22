using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Time;

namespace CarLedger.Application.Legal.UseCases.ListObligationHelp;

/// <summary>
/// Every document with its plain-Spanish help and who it applies to, for the help page. Only rules in force today; no filters, no search.
/// </summary>
public class ListObligationHelpUseCase(LegalRules legalRules)
{
    public List<ObligationHelpOutput> Execute()
    {
        DateOnly today = BogotaClock.Today();

        List<ObligationHelpOutput> outputs = legalRules.All
            .Where(rule => rule.IsInForceOn(today))
            .Select(rule => new ObligationHelpOutput(
                rule.Id,
                rule.Obligation,
                rule.Jurisdiction.Level,
                rule.Jurisdiction.Name,
                rule.AppliesTo,
                rule.Help,
                rule.Source,
                rule.SourceUrl))
            .ToList();

        return outputs;
    }
}
