using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// What the AI read from a person's ID card or licence, already parsed. Categories are empty for an ID card.
/// </summary>
public record PersonDocumentReading(
    string? FullName,
    IdentityDocumentType? DocumentType,
    string? DocumentNumber,
    string? LicenceNumber,
    List<LicenceCategory> LicenceCategories);
