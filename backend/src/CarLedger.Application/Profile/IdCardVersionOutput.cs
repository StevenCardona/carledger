namespace CarLedger.Application.Profile;

/// <summary>
/// A confirmed cédula of the history.
/// </summary>
public record IdCardVersionOutput(Guid DocumentId, DateTimeOffset UploadedAt, bool IsCurrent);
