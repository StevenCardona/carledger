using CarLedger.Models.People;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// Whether a person's licence allows the vehicle (KB §9: a warning, never a block, e.g. B1 in a school buseta).
/// </summary>
public static class CheckLicenceCategory
{
    /// <summary>
    /// False only when the rules name the categories for the vehicle, the person has categories and none of them fits.
    /// Without rules or without the person's categories there is nothing to compare.
    /// </summary>
    public static bool Fits(IEnumerable<LicenceCategory> personCategories, IReadOnlyCollection<string> allowedCategories)
    {
        List<string> held = personCategories
            .Select(category => category.Category)
            .ToList();
        bool hasNothingToCompare = allowedCategories.Count == 0 || held.Count == 0;
        if (hasNothingToCompare)
        {
            return true;
        }

        bool fits = held.Any(allowedCategories.Contains);

        return fits;
    }
}
