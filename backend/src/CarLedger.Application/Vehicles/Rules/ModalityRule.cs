using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// What a vehicle can be used for (KB §4.2): the service and types that allow it, and the optional data it asks for
/// (<c>platforms</c>, <c>company</c>, <c>route</c>, <c>internalNumber</c>, <c>operationCardNumber</c>, <c>clients</c>).
/// </summary>
public class ModalityRule
{
    public Modality Code { get; set; }

    public string Name { get; set; } = string.Empty;

    public ServiceType Service { get; set; }

    public List<VehicleType> Types { get; set; } = [];

    public List<string> ExtraData { get; set; } = [];

    /// <summary>
    /// What to suggest recording (KB §7.3).
    /// </summary>
    public QuotaSuggestion SuggestedQuota { get; set; }

    /// <summary>
    /// Public service also suggests the quota the user pays for rodamiento (KB §7.3).
    /// </summary>
    public bool SuggestsRodamiento
    {
        get
        {
            bool suggests = Service == ServiceType.Public;

            return suggests;
        }
    }
}
