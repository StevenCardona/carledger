using CarLedger.Application.Shared.Results;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Documents;
using CarLedger.Infrastructure.Files;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Shared.Documents;

/// <summary>
/// First step of every document upload (ID cards now; registration cards and licences later): checks that each file
/// is an accepted picture or PDF by its content, and turns them into the images the AI reads.
/// </summary>
public class DocumentFilePreparer(IOptions<FileStorageSettings> settings)
{
    public Result<IReadOnlyList<AiImage>> PrepareImages(IReadOnlyList<UploadedFile> files)
    {
        List<AiImage> images = [];

        foreach (UploadedFile file in files)
        {
            bool hasAcceptedSize = file.Content.Length > 0 && file.Content.Length <= settings.Value.MaxFileBytes;
            if (!hasAcceptedSize)
            {
                return Result<IReadOnlyList<AiImage>>.Failure(InvalidFile());
            }

            UploadedFileKind? kind = UploadedFileChecker.Detect(file.Content);
            if (kind is null)
            {
                return Result<IReadOnlyList<AiImage>>.Failure(InvalidFile());
            }

            string fileName = "document" + UploadedFileChecker.GetExtension(kind.Value);
            IReadOnlyList<AiImage> fileImages = DocumentImageLoader.Load(file.Content, fileName);
            images.AddRange(fileImages);
        }

        return Result<IReadOnlyList<AiImage>>.Success(images);
    }

    private static Error InvalidFile()
    {
        return Error.Validation(
            "document.invalid_file",
            "El archivo no sirve. Sube una foto (JPG, PNG o WebP) o un PDF de máximo 2 páginas, de hasta 5 MB.");
    }
}
