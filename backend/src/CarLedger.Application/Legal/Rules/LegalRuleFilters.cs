using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Which vehicles a rule applies to. An empty list or a missing value means "any".
/// </summary>
public class LegalRuleFilters
{
    public List<VehicleGroup> Groups { get; set; } = [];

    public List<VehicleType> VehicleTypes { get; set; } = [];

    public List<ServiceType> Services { get; set; } = [];

    public List<Modality> Modalities { get; set; } = [];

    /// <summary>
    /// Lowest displacement the rule covers; a vehicle without a known displacement does not match.
    /// </summary>
    public int? MinDisplacementCc { get; set; }

    /// <summary>
    /// The vehicle must have been registered before this date; a vehicle without a known registration date does not match.
    /// </summary>
    public DateOnly? RegisteredBefore { get; set; }
}
