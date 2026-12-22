using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Gives the rule that applies to a vehicle for each document. The most specific jurisdiction wins
/// (municipality, then department, then national) and, inside one file, the first rule that matches (KB §6.2).
/// A document without a matching rule does not apply to the vehicle.
/// </summary>
public static class ResolveLegalRules
{
    public static List<LegalRule> Resolve(LegalRules rules, LegalVehicleProfile vehicle, DateOnly date)
    {
        List<LegalRule> resolved = [];

        foreach (ObligationType obligation in Enum.GetValues<ObligationType>())
        {
            LegalRule? winner = FindWinner(rules, vehicle, date, obligation);
            if (winner is not null)
            {
                resolved.Add(winner);
            }
        }

        return resolved;
    }

    private static LegalRule? FindWinner(LegalRules rules, LegalVehicleProfile vehicle, DateOnly date, ObligationType obligation)
    {
        List<LegalRule> matching = rules.All
            .Where(rule => rule.Obligation == obligation)
            .Where(rule => IsVehicleJurisdiction(rule.Jurisdiction, vehicle))
            .Where(rule => rule.IsInForceOn(date))
            .Where(rule => Matches(rule.Filters, vehicle))
            .ToList();

        // OrderByDescending is stable: inside one level the file order is kept.
        LegalRule? winner = matching
            .OrderByDescending(rule => rule.Jurisdiction.Level)
            .FirstOrDefault();

        return winner;
    }

    private static bool IsVehicleJurisdiction(LegalJurisdiction jurisdiction, LegalVehicleProfile vehicle)
    {
        bool isVehicleJurisdiction = jurisdiction.Level switch
        {
            JurisdictionLevel.National => true,
            JurisdictionLevel.Department => jurisdiction.DaneCode == vehicle.DepartmentDaneCode,
            JurisdictionLevel.Municipality => jurisdiction.DaneCode == vehicle.MunicipalityDaneCode,
            _ => false
        };

        return isVehicleJurisdiction;
    }

    private static bool Matches(LegalRuleFilters filters, LegalVehicleProfile vehicle)
    {
        bool groupMatches = filters.Groups.Count == 0 || filters.Groups.Contains(vehicle.Group);
        bool typeMatches = filters.VehicleTypes.Count == 0 || filters.VehicleTypes.Contains(vehicle.Type);
        bool serviceMatches = filters.Services.Count == 0 || filters.Services.Contains(vehicle.Service);
        bool modalityMatches = filters.Modalities.Count == 0
            || (vehicle.Modality is not null && filters.Modalities.Contains(vehicle.Modality.Value));
        bool displacementMatches = filters.MinDisplacementCc is null
            || (vehicle.DisplacementCc is not null && vehicle.DisplacementCc >= filters.MinDisplacementCc);
        bool registrationMatches = filters.RegisteredBefore is null
            || (vehicle.RegistrationDate is not null && vehicle.RegistrationDate < filters.RegisteredBefore);

        return groupMatches && typeMatches && serviceMatches && modalityMatches && displacementMatches && registrationMatches;
    }
}
