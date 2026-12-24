using CarLedger.Models.Legal;

namespace CarLedger.Application.People;

/// <summary>
/// One uploaded ID card or licence of a person; the current one per type is the latest.
/// </summary>
public record PersonDocumentOutput(Guid DocumentId, DocumentType Type, DateTimeOffset UploadedAt, bool IsCurrent);
