namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// What CarLedger suggests a modality records (KB §7.3); the user can change it.
/// </summary>
public enum QuotaSuggestion
{
    None,
    DriverDailyOrWeekly,
    MonthlyPerClient,
    OneOffIncomes,
    RentalByDays
}
