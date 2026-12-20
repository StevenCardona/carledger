using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.ConfirmIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCard;
using CarLedger.Application.Profile.UseCases.GetIdCardFile;
using CarLedger.Application.Profile.UseCases.UploadIdCard;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using CarLedger.WebApi.Shared.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.Profile;

/// <summary>
/// The user's own cédula: upload and read it, confirm what was read, see the data and the history, download the pictures.
/// </summary>
[Route("api/profile/id-card")]
public class IdentityCardController(
    UploadIdCardUseCase uploadIdCard,
    ConfirmIdCardUseCase confirmIdCard,
    GetIdCardUseCase getIdCard,
    GetIdCardFileUseCase getIdCardFile) : ApiController
{
    /// <summary>
    /// Two pictures of up to 5 MB plus the form overhead.
    /// </summary>
    private const long MaxUploadBytes = 12 * 1024 * 1024;

    [HttpPost]
    [EnableRateLimiting(RateLimiting.AiPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Upload(
        [FromForm] IFormFile? front,
        [FromForm] IFormFile? back,
        CancellationToken cancellationToken)
    {
        UploadedFile? frontFile = await UploadedFileReader.ReadAsync(front, cancellationToken);
        UploadedFile? backFile = await UploadedFileReader.ReadAsync(back, cancellationToken);
        UploadIdCardInput input = new(frontFile, backFile);

        Result<IdCardOutput> result = await uploadIdCard.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPut("{documentId:guid}")]
    public async Task<IActionResult> Confirm(Guid documentId, ConfirmIdCardInput input, CancellationToken cancellationToken)
    {
        Result<IdCardOutput> result = await confirmIdCard.ExecuteAsync(CurrentUserId, documentId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        Result<IdCardHistoryOutput> result = await getIdCard.ExecuteAsync(CurrentUserId, cancellationToken);

        return FromResult(result);
    }

    [HttpGet("{documentId:guid}/front")]
    public async Task<IActionResult> GetFront(Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(documentId, DocumentSide.Front, cancellationToken);

        return response;
    }

    [HttpGet("{documentId:guid}/back")]
    public async Task<IActionResult> GetBack(Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(documentId, DocumentSide.Back, cancellationToken);

        return response;
    }

    private async Task<IActionResult> GetFileAsync(Guid documentId, DocumentSide side, CancellationToken cancellationToken)
    {
        Result<DocumentFileOutput> result = await getIdCardFile.ExecuteAsync(CurrentUserId, documentId, side, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        Response.Headers.CacheControl = "private, no-store";

        return File(result.Value!.Content, result.Value.ContentType);
    }

    private static async Task<UploadedFile?> ReadFileAsync(IFormFile? formFile, CancellationToken cancellationToken)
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
