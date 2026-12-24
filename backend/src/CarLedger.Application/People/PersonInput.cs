using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// What the user types about a person, for creating and editing. Editing replaces every field.
/// </summary>
public record PersonInput(
    string? FullName,
    IdentityDocumentType? DocumentType,
    string? DocumentNumber,
    string? Phone,
    PersonRole Role,
    string? LicenceNumber,
    List<LicenceCategoryInput>? LicenceCategories,
    string? Note);
