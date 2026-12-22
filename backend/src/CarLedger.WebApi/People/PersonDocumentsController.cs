using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.GetPersonDocumentFile;
using CarLedger.Application.People.UseCases.UploadPersonDocument;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Models.Legal;
using CarLedger.WebApi.Shared;
using CarLedger.WebApi.Shared.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.People;

/// <summary>
/// A person's ID card or driving licence: read by the AI, applied to the person, kept encrypted with its history.
/// </summary>
[Route("api/people/{personId:guid}")]
public class PersonDocumentsController(
    UploadPersonDocumentUseCase uploadDocument,
    GetPersonDocumentFileUseCase getDocumentFile) : ApiController
{
    /// <summary>
    /// Two pictures of up to 5 MB plus the form overhead.
    /// </summary>
    private const long MaxUploadBytes = 12 * 1024 * 1024;

    /// <summary>
    /// Uploads the ID card or the licence: fills what the person lacks and reports differences without blocking.
    /// </summary>
    [HttpPost("document")]
    [EnableRateLimiting(RateLimiting.AiPolicy)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Upload(
        Guid personId,
        [FromForm] DocumentType? type,
        [FromForm] IFormFile? front,
        [FromForm] IFormFile? back,
        CancellationToken cancellationToken)
    {
        UploadedFile? frontFile = await UploadedFileReader.ReadAsync(front, cancellationToken);
        UploadedFile? backFile = await UploadedFileReader.ReadAsync(back, cancellationToken);
        UploadPersonDocumentInput input = new(type, frontFile, backFile);

        Result<PersonDocumentUploadOutput> result = await uploadDocument.ExecuteAsync(CurrentUserId, personId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("documents/{documentId:guid}/front")]
    public async Task<IActionResult> GetFront(Guid personId, Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(personId, documentId, DocumentSide.Front, cancellationToken);

        return response;
    }

    [HttpGet("documents/{documentId:guid}/back")]
    public async Task<IActionResult> GetBack(Guid personId, Guid documentId, CancellationToken cancellationToken)
    {
        IActionResult response = await GetFileAsync(personId, documentId, DocumentSide.Back, cancellationToken);

        return response;
    }

    private async Task<IActionResult> GetFileAsync(Guid personId, Guid documentId, DocumentSide side, CancellationToken cancellationToken)
    {
        Result<DocumentFileOutput> result = await getDocumentFile.ExecuteAsync(CurrentUserId, personId, documentId, side, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        Response.Headers.CacheControl = "private, no-store";

        return File(result.Value!.Content, result.Value.ContentType);
    }
}
