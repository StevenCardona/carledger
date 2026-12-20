namespace CarLedger.Application.Vehicles;

/// <summary>
/// A registration card of the vehicle's history; the current one is the last confirmed.
/// </summary>
public record VehicleDocumentOutput(Guid DocumentId, DateTimeOffset UploadedAt, bool IsCurrent);
