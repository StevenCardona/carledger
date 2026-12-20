using CarLedger.Infrastructure.Files;

namespace CarLedger.Tests.Files;

public class UploadedFileCheckerTests
{
    [Fact]
    public void Detect_RecognisesPicturesByTheirFirstBytes()
    {
        byte[] jpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0];
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0];
        byte[] webp = [.. "RIFF"u8.ToArray(), 0, 0, 0, 0, .. "WEBP"u8.ToArray()];

        Assert.Equal(UploadedFileKind.Jpeg, UploadedFileChecker.Detect(jpeg));
        Assert.Equal(UploadedFileKind.Png, UploadedFileChecker.Detect(png));
        Assert.Equal(UploadedFileKind.Webp, UploadedFileChecker.Detect(webp));
    }

    [Fact]
    public void Detect_RejectsAProgramRenamedAsAPicture()
    {
        byte[] executable = [.. "MZ"u8.ToArray(), .. new byte[200]];

        UploadedFileKind? kind = UploadedFileChecker.Detect(executable);

        Assert.Null(kind);
    }

    [Fact]
    public void Detect_RejectsEmptyAndTinyFiles()
    {
        Assert.Null(UploadedFileChecker.Detect([]));
        Assert.Null(UploadedFileChecker.Detect([0xFF]));
    }

    [Fact]
    public void Detect_RejectsABrokenPdf()
    {
        byte[] brokenPdf = [.. "%PDF-1.4 this is not a pdf"u8.ToArray()];

        UploadedFileKind? kind = UploadedFileChecker.Detect(brokenPdf);

        Assert.Null(kind);
    }
}
