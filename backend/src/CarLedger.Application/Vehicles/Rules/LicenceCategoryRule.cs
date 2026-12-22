using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// A driving licence category and the vehicles it allows to drive in one service (normativa §15).
/// </summary>
public class LicenceCategoryRule
{
    public string Category { get; set; } = string.Empty;

    public ServiceType Service { get; set; }

    public List<VehicleType> Types { get; set; } = [];

    /// <summary>
    /// Largest displacement the category allows (A1: motos up to 125 cc); null = any.
    /// </summary>
    public int? MaxDisplacementCc { get; set; }
}
