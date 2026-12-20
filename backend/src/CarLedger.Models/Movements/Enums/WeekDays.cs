namespace CarLedger.Models.Movements;

/// <summary>
/// Days of the week a daily fixed quota applies (default Monday to Saturday).
/// </summary>
[Flags]
public enum WeekDays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64
}
