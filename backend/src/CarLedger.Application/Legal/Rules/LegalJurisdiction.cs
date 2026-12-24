namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// The jurisdiction of one rules file: national, or a department or municipality by its DANE code.
/// </summary>
public class LegalJurisdiction
{
    public JurisdictionLevel Level { get; set; }

    /// <summary>
    /// DANE code of the department (2 digits) or municipality (5 digits); null for national rules.
    /// </summary>
    public string? DaneCode { get; set; }

    public string Name { get; set; } = string.Empty;
}
