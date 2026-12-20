namespace CarLedger.Models.People;

/// <summary>
/// One category of a driving licence with its own expiry date (KB §5.4). Stored as jsonb inside the person.
/// </summary>
public class LicenceCategory
{
    public string Category { get; set; } = string.Empty;

    public DateOnly? ExpiryDate { get; set; }
}
