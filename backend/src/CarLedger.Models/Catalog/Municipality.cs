using CarLedger.Models.Shared;

namespace CarLedger.Models.Catalog;

/// <summary>
/// A municipality (DIVIPOLA). The registration municipality of a vehicle decides its legal rules (KB §6.2).
/// </summary>
public class Municipality : Entity
{
    public string DaneCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// <see cref="Name"/> without accents and in upper case, so a search for "bogota" finds "Bogotá".
    /// </summary>
    public string NormalizedName { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }

    public Department? Department { get; set; }
}
