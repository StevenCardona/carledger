namespace CarLedger.Application.Shared.Documents;

/// <summary>
/// A file received in an upload, already read into memory by the controller (its size is limited before that).
/// </summary>
public record UploadedFile(byte[] Content);
