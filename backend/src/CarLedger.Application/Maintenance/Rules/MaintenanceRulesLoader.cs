using System.Text.Json;
using System.Text.Json.Serialization;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// Reads <c>rules/maintenance.json</c> at startup. A wrong file stops the app with the file and the field. Type codes
/// are checked against the catalog when the plan is read, because the catalog lives in the database.
/// </summary>
public static class MaintenanceRulesLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static MaintenanceRules Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        MaintenanceRules rules;
        try
        {
            rules = JsonSerializer.Deserialize<MaintenanceRules>(json, JsonOptions)
                ?? throw new InvalidOperationException("The file is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{filePath} is not valid: {exception.Message}");
        }

        Validate(rules, filePath);

        return rules;
    }

    private static void Validate(MaintenanceRules rules, string filePath)
    {
        bool isValidThreshold = rules.ComparisonMinDifference is > 0 and < 1;
        if (!isValidThreshold)
        {
            throw new InvalidOperationException($"{filePath}: comparisonMinDifference must be between 0 and 1.");
        }

        foreach (VehicleGroup group in Enum.GetValues<VehicleGroup>())
        {
            int count = rules.Groups.Count(candidate => candidate.Group == group);
            if (count != 1)
            {
                throw new InvalidOperationException($"{filePath}: groups needs exactly one entry for the group {group}.");
            }
        }

        foreach (GroupMaintenanceIntervals group in rules.Groups)
        {
            CheckItems(group.Items, $"groups.{group.Group}", true, filePath);
        }

        CheckItems(rules.PublicService, "publicService", false, filePath);
    }

    private static void CheckItems(List<MaintenanceInterval> items, string field, bool needsInterval, string filePath)
    {
        foreach (MaintenanceInterval item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Type))
            {
                throw new InvalidOperationException($"{filePath}: {field} has an item without a type.");
            }

            bool hasInterval = item.Km is not null || item.Months is not null;
            if (needsInterval && !hasInterval)
            {
                throw new InvalidOperationException($"{filePath}: {field}.{item.Type} needs km or months.");
            }

            bool isValidKm = item.Km is null or >= MaintenanceLimits.MinIntervalKm and <= MaintenanceLimits.MaxIntervalKm;
            bool isValidMonths = item.Months is null or >= MaintenanceLimits.MinIntervalMonths and <= MaintenanceLimits.MaxIntervalMonths;
            if (!isValidKm || !isValidMonths)
            {
                throw new InvalidOperationException($"{filePath}: {field}.{item.Type} has an interval out of range.");
            }
        }

        bool hasDuplicates = items.GroupBy(item => item.Type).Any(sameType => sameType.Count() > 1);
        if (hasDuplicates)
        {
            throw new InvalidOperationException($"{filePath}: {field} repeats a type.");
        }
    }
}
