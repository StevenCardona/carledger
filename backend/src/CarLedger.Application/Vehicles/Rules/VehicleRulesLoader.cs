using System.Text.Json;
using System.Text.Json.Serialization;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// Reads <c>rules/vehicle-types.json</c> and checks it is consistent. A wrong file stops the API at startup with a
/// message that says what to fix, never a wrong answer later.
/// </summary>
public static class VehicleRulesLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static VehicleRules Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        VehicleRules rules;
        try
        {
            rules = JsonSerializer.Deserialize<VehicleRules>(json, JsonOptions)
                ?? throw new InvalidOperationException("The file is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{filePath} is not valid: {exception.Message}");
        }

        Validate(rules, filePath);

        return rules;
    }

    private static void Validate(VehicleRules rules, string filePath)
    {
        foreach (VehicleType type in Enum.GetValues<VehicleType>())
        {
            bool hasRule = rules.Types.Any(rule => rule.Code == type);
            if (!hasRule)
            {
                throw new InvalidOperationException($"{filePath}: the vehicle type {type} has no rule.");
            }
        }

        foreach (Modality modality in Enum.GetValues<Modality>())
        {
            bool hasRule = rules.Modalities.Any(rule => rule.Code == modality);
            if (!hasRule)
            {
                throw new InvalidOperationException($"{filePath}: the modality {modality} has no rule.");
            }
        }

        foreach (ModalityRule modality in rules.Modalities)
        {
            foreach (VehicleType type in modality.Types)
            {
                VehicleTypeRule? typeRule = rules.Types.FirstOrDefault(rule => rule.Code == type);
                bool typeAllowsService = typeRule is not null && typeRule.Services.Contains(modality.Service);
                if (!typeAllowsService)
                {
                    throw new InvalidOperationException(
                        $"{filePath}: the modality {modality.Code} lists {type}, which cannot have the {modality.Service} service.");
                }
            }
        }

        foreach (LicenceCategoryRule licence in rules.LicenceCategories)
        {
            bool isKnownCategory = LicenceCategoryCodes.All.Contains(licence.Category);
            if (!isKnownCategory)
            {
                throw new InvalidOperationException($"{filePath}: licence category \"{licence.Category}\" is not a Colombian category.");
            }

            foreach (VehicleType type in licence.Types)
            {
                VehicleTypeRule? typeRule = rules.Types.FirstOrDefault(rule => rule.Code == type);
                bool typeAllowsService = typeRule is not null && typeRule.Services.Contains(licence.Service);
                if (!typeAllowsService)
                {
                    throw new InvalidOperationException(
                        $"{filePath}: licence category {licence.Category} lists {type}, which cannot have the {licence.Service} service.");
                }
            }
        }

        foreach (VehicleTypeRule type in rules.Types)
        {
            bool hasModality = rules.Modalities.Any(modality => modality.Types.Contains(type.Code));
            if (!hasModality)
            {
                throw new InvalidOperationException($"{filePath}: the vehicle type {type.Code} has no modality.");
            }
        }

        if (rules.MustMatch.MustBeRead.Count == 0)
        {
            throw new InvalidOperationException($"{filePath}: mustMatch.mustBeRead is empty.");
        }
    }
}
