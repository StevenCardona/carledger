using CarLedger.Application.Shared.Documents;
using CarLedger.Models.Legal;

namespace CarLedger.Application.People.UseCases.UploadPersonDocument;

/// <summary>
/// A person's ID card or driving licence (KB §5.3): front required, back optional.
/// </summary>
public record UploadPersonDocumentInput(DocumentType? Type, UploadedFile? Front, UploadedFile? Back);
