namespace CarLedger.Models.People;

/// <summary>
/// Inactive people are never deleted: their history stays (KB §9).
/// </summary>
public enum PersonStatus
{
    Active,
    Inactive
}
