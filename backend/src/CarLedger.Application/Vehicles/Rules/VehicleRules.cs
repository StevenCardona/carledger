using CarLedger.Application.Shared.Text;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// The content of <c>rules/vehicle-types.json</c>: types, modalities and the fields the form must match.
/// </summary>
public class VehicleRules
{
    public MustMatchRule MustMatch { get; set; } = new();

    public List<string> UnsupportedClasses { get; set; } = [];

    public List<VehicleTypeRule> Types { get; set; } = [];

    public List<ModalityRule> Modalities { get; set; } = [];

    public List<LicenceCategoryRule> LicenceCategories { get; set; } = [];

    /// <summary>
    /// Licence categories that allow driving a vehicle of this type and service. Empty when the rules do not say (the check is skipped).
    /// A vehicle without a known displacement accepts every moto category.
    /// </summary>
    public List<string> FindLicenceCategories(VehicleType type, ServiceType service, int? displacementCc)
    {
        List<string> categories = LicenceCategories
            .Where(rule => rule.Service == service && rule.Types.Contains(type))
            .Where(rule => rule.MaxDisplacementCc is null || displacementCc is null || displacementCc <= rule.MaxDisplacementCc)
            .Select(rule => rule.Category)
            .ToList();

        return categories;
    }

    /// <summary>
    /// Types a card can be, given its class and service: usually one (an automobile in public service is a taxi),
    /// two for a truck (the user says how many axles). Empty when the class is not one of v1.
    /// </summary>
    public List<VehicleTypeRule> FindTypes(string? vehicleClass, ServiceType service)
    {
        string normalizedClass = TextNormalizer.Normalize(vehicleClass);

        List<VehicleTypeRule> types = Types
            .Where(type => type.Classes.Contains(normalizedClass) && type.Services.Contains(service))
            .ToList();

        return types;
    }

    public bool IsUnsupportedClass(string? vehicleClass)
    {
        string normalizedClass = TextNormalizer.Normalize(vehicleClass);

        bool isUnsupported = UnsupportedClasses.Any(unsupported => normalizedClass.Contains(unsupported));

        return isUnsupported;
    }

    public bool IsKnownClass(string? vehicleClass)
    {
        string normalizedClass = TextNormalizer.Normalize(vehicleClass);

        bool isKnown = Types.Any(type => type.Classes.Contains(normalizedClass));

        return isKnown;
    }

    public ModalityRule? FindModality(Modality modality)
    {
        ModalityRule? rule = Modalities.FirstOrDefault(candidate => candidate.Code == modality);

        return rule;
    }
}
