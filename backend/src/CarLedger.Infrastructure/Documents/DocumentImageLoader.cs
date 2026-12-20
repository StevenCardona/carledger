using System.Runtime.Versioning;
using CarLedger.Infrastructure.Ai;
using PDFtoImage;
using SkiaSharp;

namespace CarLedger.Infrastructure.Documents;

/// <summary>
/// Turns an uploaded document (photo or PDF) into the images the AI reads. A PDF page becomes one PNG;
/// the first <see cref="MaxPdfPages"/> pages are used (a card or ID has a front and a back).
/// </summary>
[SupportedOSPlatform("windows")]
[SupportedOSPlatform("linux")]
public static class DocumentImageLoader
{
    public const int MaxPdfPages = 2;

    private const int PdfRenderDpi = 200;

    public static IReadOnlyList<AiImage> Load(byte[] fileBytes, string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (extension == ".pdf")
        {
            return RenderPdf(fileBytes);
        }

        string mediaType = GetImageMediaType(extension);

        return [new AiImage(fileBytes, mediaType)];
    }

    private static List<AiImage> RenderPdf(byte[] pdfBytes)
    {
        List<AiImage> pages = [];
        int pageCount = Conversion.GetPageCount(pdfBytes);
        int pagesToRender = Math.Min(pageCount, MaxPdfPages);
        RenderOptions renderOptions = new(Dpi: PdfRenderDpi);

        for (int pageIndex = 0; pageIndex < pagesToRender; pageIndex++)
        {
            using SKBitmap bitmap = Conversion.ToImage(pdfBytes, pageIndex, options: renderOptions);
            using SKData pngData = bitmap.Encode(SKEncodedImageFormat.Png, 100);
            pages.Add(new AiImage(pngData.ToArray(), "image/png"));
        }

        return pages;
    }

    private static string GetImageMediaType(string extension)
    {
        switch (extension)
        {
            case ".jpg":
            case ".jpeg":
                return "image/jpeg";
            case ".png":
                return "image/png";
            case ".webp":
                return "image/webp";
            default:
                throw new NotSupportedException($"Unsupported document type '{extension}'.");
        }
    }
}
