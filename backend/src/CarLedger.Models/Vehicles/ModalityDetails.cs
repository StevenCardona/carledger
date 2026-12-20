namespace CarLedger.Models.Vehicles;

/// <summary>
/// The optional data each modality asks for (KB §4.2): platforms, affiliating company, internal number,
/// operation card, route, clients or schools. Stored as jsonb inside the modality row.
/// </summary>
public class ModalityDetails
{
    public List<string> Platforms { get; set; } = [];

    public string? Company { get; set; }

    public string? InternalNumber { get; set; }

    public string? OperationCardNumber { get; set; }

    public string? Route { get; set; }

    public List<string> Clients { get; set; } = [];
}
