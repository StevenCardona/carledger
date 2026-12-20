using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// A department of Colombia (DIVIPOLA code of DANE).
/// </summary>
public class Department : Entity
{
    public string DaneCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
