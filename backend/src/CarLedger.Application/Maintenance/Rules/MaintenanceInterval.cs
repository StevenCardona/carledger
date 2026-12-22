namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// A reference item: the maintenance type code and its interval in km and/or months (none = the user sets it).
/// </summary>
public class MaintenanceInterval
{
    public string Type { get; set; } = string.Empty;

    public int? Km { get; set; }

    public int? Months { get; set; }
}
