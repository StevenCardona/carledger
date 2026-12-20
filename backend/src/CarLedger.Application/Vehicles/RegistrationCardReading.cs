namespace CarLedger.Application.Vehicles;

/// <summary>
/// What the AI reads from a registration card (licencia de tránsito), front and back (KB §5.4). Every value is
/// text exactly as printed, or null when the card does not show it (asterisks, empty or unreadable); the server
/// normalises and compares later.
/// </summary>
public sealed class RegistrationCardReading
{
    public string? Plate { get; set; }

    public string? Brand { get; set; }

    public string? Line { get; set; }

    public string? Model { get; set; }

    public string? DisplacementCc { get; set; }

    public string? Color { get; set; }

    public string? ServiceType { get; set; }

    public string? VehicleClass { get; set; }

    public string? BodyType { get; set; }

    public string? Fuel { get; set; }

    public string? Capacity { get; set; }

    public string? EngineNumber { get; set; }

    public string? Vin { get; set; }

    public string? SerialNumber { get; set; }

    public string? ChassisNumber { get; set; }

    public string? RegistrationDate { get; set; }

    public string? TransitAuthority { get; set; }

    public string? LicenceNumber { get; set; }

    public string? OwnerName { get; set; }

    public string? OwnerDocumentType { get; set; }

    public string? OwnerDocumentNumber { get; set; }
}
