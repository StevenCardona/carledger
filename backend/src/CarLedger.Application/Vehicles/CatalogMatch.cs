namespace CarLedger.Application.Vehicles;

/// <summary>
/// The catalog make and line that match the text on a card; null when the catalog does not have them.
/// </summary>
public record CatalogMatch(Guid? MakeId, Guid? ModelId);
