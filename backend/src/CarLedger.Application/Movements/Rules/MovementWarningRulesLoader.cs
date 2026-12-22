using System.Text.Json;
using System.Text.Json.Serialization;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Reads <c>rules/movement-warnings.json</c> at startup. A wrong file stops the app with the file and the field.
/// </summary>
public static class MovementWarningRulesLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static MovementWarningRules Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        MovementWarningRules rules;
        try
        {
            rules = JsonSerializer.Deserialize<MovementWarningRules>(json, JsonOptions)
                ?? throw new InvalidOperationException("The file is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{filePath} is not valid: {exception.Message}");
        }

        Validate(rules, filePath);

        return rules;
    }

    private static void Validate(MovementWarningRules rules, string filePath)
    {
        CheckRange(rules.PricePerGallon, "pricePerGallon", filePath);

        foreach (VehicleGroup group in Enum.GetValues<VehicleGroup>())
        {
            int count = rules.KmPerGallon.Count(range => range.Group == group);
            if (count != 1)
            {
                throw new InvalidOperationException($"{filePath}: kmPerGallon needs exactly one range for the group {group}.");
            }
        }

        foreach (GroupKmPerGallonRange range in rules.KmPerGallon)
        {
            CheckRange(range, $"kmPerGallon.{range.Group}", filePath);
        }

        bool isValidOutlier = rules.OutlierExpense.Factor > 1 && rules.OutlierExpense.MinPreviousExpenses >= 1;
        if (!isValidOutlier)
        {
            throw new InvalidOperationException($"{filePath}: outlierExpense needs a factor above 1 and minPreviousExpenses of at least 1.");
        }
    }

    private static void CheckRange(ValueRange range, string field, string filePath)
    {
        bool isValid = range.Min > 0 && range.Max > range.Min;
        if (!isValid)
        {
            throw new InvalidOperationException($"{filePath}: {field} needs a min above 0 and a max above the min.");
        }
    }
}
