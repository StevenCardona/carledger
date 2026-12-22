using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Reads <c>national.json</c>, <c>departments/*.json</c> and <c>municipalities/*.json</c> from the rules folder and checks them.
/// A wrong file stops the API at startup with a message that names the file and the field to fix (KB §6.2).
/// </summary>
public static partial class LegalRulesLoader
{
    private const int MaxHelpLength = 400;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public static LegalRules Load(string rulesFolder)
    {
        List<LegalRule> all = [];

        string nationalPath = Path.Combine(rulesFolder, "national.json");
        all.AddRange(LoadFile(nationalPath, JurisdictionLevel.National, null));

        foreach (string departmentPath in ListFiles(rulesFolder, "departments"))
        {
            string daneCode = ReadDaneCode(departmentPath, 2);
            all.AddRange(LoadFile(departmentPath, JurisdictionLevel.Department, daneCode));
        }

        foreach (string municipalityPath in ListFiles(rulesFolder, "municipalities"))
        {
            string daneCode = ReadDaneCode(municipalityPath, 5);
            all.AddRange(LoadFile(municipalityPath, JurisdictionLevel.Municipality, daneCode));
        }

        CheckUniqueIds(all);

        LegalRules rules = new() { All = all };

        return rules;
    }

    private static List<string> ListFiles(string rulesFolder, string subfolder)
    {
        string folder = Path.Combine(rulesFolder, subfolder);
        if (!Directory.Exists(folder))
        {
            return [];
        }

        List<string> files = Directory.GetFiles(folder, "*.json").Order(StringComparer.Ordinal).ToList();

        return files;
    }

    private static string ReadDaneCode(string filePath, int length)
    {
        string daneCode = Path.GetFileNameWithoutExtension(filePath);
        bool isValidCode = daneCode.Length == length && daneCode.All(char.IsAsciiDigit);
        if (!isValidCode)
        {
            throw new InvalidOperationException($"{filePath}: the file name must be the {length}-digit DANE code.");
        }

        return daneCode;
    }

    private static List<LegalRule> LoadFile(string filePath, JurisdictionLevel level, string? daneCode)
    {
        string json = File.ReadAllText(filePath);

        LegalRuleFile file;
        try
        {
            file = JsonSerializer.Deserialize<LegalRuleFile>(json, JsonOptions)
                ?? throw new InvalidOperationException($"{filePath} is empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{filePath} is not valid at {exception.Path}: {exception.Message}");
        }

        if (string.IsNullOrWhiteSpace(file.Name))
        {
            throw new InvalidOperationException($"{filePath}: name is required.");
        }

        LegalJurisdiction jurisdiction = new() { Level = level, DaneCode = daneCode, Name = file.Name };
        for (int index = 0; index < file.Rules.Count; index++)
        {
            LegalRule rule = file.Rules[index];
            string location = $"{filePath}: rules[{index}]";
            Validate(rule, location);
            rule.Jurisdiction = jurisdiction;
        }

        return file.Rules;
    }

    private static void Validate(LegalRule rule, string location)
    {
        if (!RuleIdPattern().IsMatch(rule.Id))
        {
            throw new InvalidOperationException($"{location}.id must use lowercase letters, digits, dots and dashes (up to 100).");
        }

        // Driving licences belong to people, not vehicles (BC-11).
        if (rule.Obligation == ObligationType.DrivingLicence)
        {
            throw new InvalidOperationException($"{location}.obligation DrivingLicence is not a vehicle document.");
        }

        RequireText(rule.Source, $"{location}.source");
        RequireText(rule.AppliesTo, $"{location}.appliesTo");
        RequireText(rule.Help, $"{location}.help");
        if (rule.Help.Length > MaxHelpLength)
        {
            throw new InvalidOperationException($"{location}.help must have at most {MaxHelpLength} characters.");
        }

        if (rule.VerifiedOn is null)
        {
            throw new InvalidOperationException($"{location}.verifiedOn is required.");
        }

        bool hasInvalidValidity = rule.ValidFrom is not null && rule.ValidTo is not null && rule.ValidTo < rule.ValidFrom;
        if (hasInvalidValidity)
        {
            throw new InvalidOperationException($"{location}.validTo must not be before validFrom.");
        }

        ValidateEffect(rule.Effect, $"{location}.effect");
    }

    private static void ValidateEffect(LegalRuleEffect effect, string location)
    {
        RequireRange(effect.PeriodMonths, 1, 120, $"{location}.periodMonths");
        RequireRange(effect.FirstDueAfterYears, 1, 50, $"{location}.firstDueAfterYears");
        RequireRange(effect.UsefulLifeYears, 1, 100, $"{location}.usefulLifeYears");

        if (effect.AnnualAmount is < 0)
        {
            throw new InvalidOperationException($"{location}.annualAmount must not be negative.");
        }

        bool hasStartWithoutYears = effect.FirstDueRegisteredFrom is not null && effect.FirstDueAfterYears is null;
        if (hasStartWithoutYears)
        {
            throw new InvalidOperationException($"{location}.firstDueRegisteredFrom needs firstDueAfterYears.");
        }

        bool mixesUsefulLife = effect.UsefulLifeYears is not null && (effect.PeriodMonths is not null || effect.FirstDueAfterYears is not null);
        if (mixesUsefulLife)
        {
            throw new InvalidOperationException($"{location}.usefulLifeYears cannot be combined with periodMonths or firstDueAfterYears.");
        }
    }

    private static void RequireText(string value, string location)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{location} is required.");
        }
    }

    private static void RequireRange(int? value, int minimum, int maximum, string location)
    {
        bool isOutOfRange = value is not null && (value < minimum || value > maximum);
        if (isOutOfRange)
        {
            throw new InvalidOperationException($"{location} must be from {minimum} to {maximum}.");
        }
    }

    private static void CheckUniqueIds(List<LegalRule> rules)
    {
        string? repeatedId = rules
            .GroupBy(rule => rule.Id)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .FirstOrDefault();
        if (repeatedId is not null)
        {
            throw new InvalidOperationException($"Legal rules: the id \"{repeatedId}\" is used more than once.");
        }
    }

    [GeneratedRegex("^[a-z0-9.-]{1,100}$")]
    private static partial Regex RuleIdPattern();
}
