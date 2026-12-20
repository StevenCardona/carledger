namespace CarLedger.Application.People;

/// <summary>
/// One category of a driving licence with its own expiry date (KB §5.4).
/// </summary>
public sealed class DrivingLicenceCategory
{
    public string? Category { get; set; }

    public string? ExpiryDate { get; set; }
}
