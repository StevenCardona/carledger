using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

/// <summary>
/// A person with licence state, assignment history (newest first) and document history.
/// LicenceStatus is the most urgent of the categories; NoData without dates.
/// </summary>
public record PersonDetailOutput(
    Guid Id,
    string FullName,
    IdentityDocumentType? DocumentType,
    string? DocumentNumber,
    string? Phone,
    PersonRole Role,
    string? LicenceNumber,
    IReadOnlyList<LicenceCategoryOutput> LicenceCategories,
    ObligationStatus LicenceStatus,
    string? Note,
    PersonStatus Status,
    bool IsGenericClient,
    IReadOnlyList<PersonAssignmentOutput> Assignments,
    IReadOnlyList<PersonDocumentOutput> Documents);
