namespace CarLedger.Application.Dashboard;

/// <summary>
/// The one tip to show; the app writes the text from the kind and these fields.
/// </summary>
public record TipOutput(
    string Key,
    TipKind Kind,
    Guid? VehicleId,
    string? Plate,
    string? LineName,
    DateOnly? DueDate,
    string? PersonName,
    decimal? Amount);
