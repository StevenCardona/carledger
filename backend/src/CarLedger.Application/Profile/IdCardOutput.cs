namespace CarLedger.Application.Profile;

/// <summary>
/// The fields of a cédula as read (before confirming) or as confirmed by the user.
/// </summary>
public record IdCardOutput(
    Guid DocumentId,
    DateTimeOffset UploadedAt,
    string? DocumentNumber,
    string? LastNames,
    string? FirstNames,
    string? BirthDate);
