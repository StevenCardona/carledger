namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Every legal rule loaded at startup, national first, then departments, then municipalities, each in file order.
/// </summary>
public class LegalRules
{
    public List<LegalRule> All { get; set; } = [];
}
