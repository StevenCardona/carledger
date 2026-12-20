namespace CarLedger.Infrastructure.Files;

/// <summary>
/// What a file really is, decided from its first bytes and not from its name.
/// </summary>
public enum UploadedFileKind
{
    Jpeg,
    Png,
    Webp,
    Pdf
}
