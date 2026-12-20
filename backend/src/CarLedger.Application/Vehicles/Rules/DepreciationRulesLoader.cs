using System.Text.Json;

namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// Reads <c>rules/depreciation.json</c> and checks it. A wrong file stops the API at startup with a message that says what to fix.
/// </summary>
public static class DepreciationRulesLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static DepreciationRules Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        DepreciationRules rules;
        try
        {
            rules = JsonSerializer.Deserialize<DepreciationRules>(json, JsonOptions)
                ?? throw new InvalidOperationException("The file is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{filePath} is not valid: {exception.Message}");
        }

        Validate(rules, filePath);

        return rules;
    }

    private static void Validate(DepreciationRules rules, string filePath)
    {
        if (rules.Method != "StraightLine")
        {
            throw new InvalidOperationException($"{filePath}: method \"{rules.Method}\" is not supported; use StraightLine.");
        }

        bool isValidRate = rules.AnnualRatePercent > 0 && rules.AnnualRatePercent <= 100;
        if (!isValidRate)
        {
            throw new InvalidOperationException($"{filePath}: annualRatePercent must be above 0 and at most 100.");
        }

        bool isValidResidual = rules.ResidualPercent >= 0 && rules.ResidualPercent < 100;
        if (!isValidResidual)
        {
            throw new InvalidOperationException($"{filePath}: residualPercent must be from 0 to less than 100.");
        }
    }
}
