using PDFtoImage;

namespace CarLedger.Infrastructure.Files;

/// <summary>
/// Accepts only pictures (JPEG, PNG, WebP) and PDFs of one or two pages, recognised by their content (magic bytes),
/// never by their name or declared type.
/// </summary>
public static class UploadedFileChecker
{
    private const int MaxPdfPages = 2;

    /// <summary>
    /// The kind of the file, or null when it is not an accepted one.
    /// </summary>
    public static UploadedFileKind? Detect(byte[] content)
    {
        if (StartsWith(content, [0xFF, 0xD8, 0xFF]))
        {
            return UploadedFileKind.Jpeg;
        }

        if (StartsWith(content, [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
        {
            return UploadedFileKind.Png;
        }

        bool isWebp = content.Length >= 12
            && StartsWith(content, "RIFF"u8.ToArray())
            && content.AsSpan(8, 4).SequenceEqual("WEBP"u8);
        if (isWebp)
        {
            return UploadedFileKind.Webp;
        }

        if (StartsWith(content, "%PDF-"u8.ToArray()) && HasAcceptedPageCount(content))
        {
            return UploadedFileKind.Pdf;
        }

        return null;
    }

    public static string GetContentType(UploadedFileKind kind)
    {
        switch (kind)
        {
            case UploadedFileKind.Jpeg:
                return "image/jpeg";
            case UploadedFileKind.Png:
                return "image/png";
            case UploadedFileKind.Webp:
                return "image/webp";
            default:
                return "application/pdf";
        }
    }

    public static string GetExtension(UploadedFileKind kind)
    {
        switch (kind)
        {
            case UploadedFileKind.Jpeg:
                return ".jpg";
            case UploadedFileKind.Png:
                return ".png";
            case UploadedFileKind.Webp:
                return ".webp";
            default:
                return ".pdf";
        }
    }

    private static bool StartsWith(byte[] content, byte[] signature)
    {
        bool startsWithSignature = content.Length >= signature.Length
            && content.AsSpan(0, signature.Length).SequenceEqual(signature);

        return startsWithSignature;
    }

    private static bool HasAcceptedPageCount(byte[] pdfBytes)
    {
        try
        {
            int pageCount = Conversion.GetPageCount(pdfBytes);

            return pageCount >= 1 && pageCount <= MaxPdfPages;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
