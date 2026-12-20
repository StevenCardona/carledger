using CarLedger.Application.Shared.Documents;

namespace CarLedger.Application.Vehicles.UseCases.ReadRegistrationCard;

/// <summary>
/// The front is required; the back is optional (a PDF with both sides is a single file).
/// </summary>
public record ReadRegistrationCardInput(UploadedFile? Front, UploadedFile? Back);
