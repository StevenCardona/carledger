namespace CarLedger.Application.People;

/// <summary>
/// The result of uploading a person's document: the saved document, the differences found and the person as it is now.
/// </summary>
public record PersonDocumentUploadOutput(
    PersonDocumentOutput Document,
    IReadOnlyList<DocumentDifferenceOutput> Differences,
    PersonDetailOutput Person);
