namespace CarLedger.Models.Vehicles;

/// <summary>
/// Where an odometer reading came from (KB §4.5).
/// </summary>
public enum OdometerSource
{
    Initial,
    Manual,
    FuelLog,
    Maintenance,
    Expense,
    Income
}
