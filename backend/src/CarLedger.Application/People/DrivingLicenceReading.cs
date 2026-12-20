namespace CarLedger.Application.People;

/// <summary>
/// What the AI reads from a driving licence (licencia de conducción), front and back (KB §5.4).
/// Text exactly as printed, or null.
/// </summary>
public sealed class DrivingLicenceReading
{
    public string? HolderName { get; set; }

    public string? DocumentType { get; set; }

    public string? DocumentNumber { get; set; }

    public string? LicenceNumber { get; set; }

    public string? TransitAuthority { get; set; }

    public List<DrivingLicenceCategory> Categories { get; set; } = [];
}
