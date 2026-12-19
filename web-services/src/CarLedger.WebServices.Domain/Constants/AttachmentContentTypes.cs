namespace CarLedger.WebServices.Domain.Constants;

/// <summary>MIME allowlist and size limits for attachment uploads.</summary>
public static class AttachmentContentTypes
{
    public const long MaxSizeBytes = 5L * 1024L * 1024L;

    public const int PresignMinutes = 15;

    public static readonly IReadOnlySet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp",
        "application/pdf"
    };

    public static readonly IReadOnlySet<string> Images = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    public static bool IsAllowed(string? contentType) =>
        !string.IsNullOrWhiteSpace(contentType) && Allowed.Contains(contentType.Trim());

    public static bool IsImage(string? contentType) =>
        !string.IsNullOrWhiteSpace(contentType) && Images.Contains(contentType.Trim());
}
