namespace CarLedger.Infrastructure.Files;

/// <summary>
/// Settings of the <c>Storage</c> and <c>Uploads</c> sections.
/// </summary>
public class FileStorageSettings
{
    public const string SectionName = "Storage";

    /// <summary>
    /// Folder where the encrypted files are kept, outside the web root. Relative paths start at the API's content root.
    /// </summary>
    public string RootPath { get; set; } = "../../../data/files";

    /// <summary>
    /// Largest accepted file, in bytes (5 MB).
    /// </summary>
    public long MaxFileBytes { get; set; } = 5_242_880;
}
