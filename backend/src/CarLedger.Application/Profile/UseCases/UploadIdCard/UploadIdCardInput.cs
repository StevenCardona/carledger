using CarLedger.Application.Shared.Documents;

namespace CarLedger.Application.Profile.UseCases.UploadIdCard;

/// <summary>
/// The front is required; the back is optional (a PDF with both sides is a single file).
/// </summary>
public record UploadIdCardInput(UploadedFile? Front, UploadedFile? Back);
