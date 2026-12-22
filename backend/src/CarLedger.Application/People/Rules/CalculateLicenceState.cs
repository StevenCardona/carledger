using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.People;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// Licence due state (KB §9, §11): the earliest expiry among the categories decides, with the user's alert lead days.
/// NoData when no category has a date.
/// </summary>
public static class CalculateLicenceState
{
    public static LicenceState Calculate(IEnumerable<LicenceCategory> categories, DateOnly today, int alertLeadDays)
    {
        DateOnly? nextExpiry = categories
            .Where(category => category.ExpiryDate is not null)
            .Select(category => category.ExpiryDate)
            .Min();
        ObligationStatus status = CalculateObligationStatus.Calculate(nextExpiry, today, alertLeadDays);

        LicenceState state = new(status, nextExpiry);

        return state;
    }
}
