namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Where a legal rule comes from. The most specific level wins: municipality, then department, then national (KB §6.2).
/// </summary>
public enum JurisdictionLevel
{
    National,
    Department,
    Municipality
}
