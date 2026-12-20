using CarLedger.Application.Shared.Documents;

namespace CarLedger.WebApi.Shared;

/// <summary>
/// Reads an uploaded form file into memory for a use case. Its size is limited by the endpoint before this runs.
/// </summary>
public static class UploadedFileReader
{
    public static async Task<UploadedFile?> ReadAsync(IFormFile? formFile, CancellationToken cancellationToken)
    {
        if (formFile is null)
        {
            return null;
        }

        await using Stream stream = formFile.OpenReadStream();
        using MemoryStream buffer = new();
        await stream.CopyToAsync(buffer, cancellationToken);

        UploadedFile file = new(buffer.ToArray());

        return file;
    }
}
