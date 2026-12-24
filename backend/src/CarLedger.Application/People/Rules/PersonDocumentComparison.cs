using CarLedger.Models.People;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// What to fill in the person and what to report. A null "to fill" value leaves the field as it is.
/// </summary>
public record PersonDocumentComparison(
    List<DocumentDifferenceOutput> Differences,
    IdentityDocumentType? DocumentTypeToFill,
    string? DocumentNumberToFill,
    string? LicenceNumberToFill,
    List<LicenceCategory>? LicenceCategoriesToSet);
