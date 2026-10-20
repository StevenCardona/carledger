using CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.DeleteAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;
using CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Attachments;

/// <summary>Attachment upload, metadata, content (local provider), and soft delete.</summary>
[ApiController]
[Authorize]
[Route("api/v1/attachments")]
public sealed class AttachmentsController(
    ICreateAttachmentUseCase createAttachment,
    IGetAttachmentUseCase getAttachment,
    IDeleteAttachmentUseCase deleteAttachment,
    IGetAttachmentContentUseCase getAttachmentContent,
    IClerkIdentityResolver identityResolver) : ControllerBase
{
    private const long MultipartLimitBytes = AttachmentContentTypes.MaxSizeBytes + (100 * 1024);

    /// <summary>Uploads a file for a vehicle owned by the caller.</summary>
    [HttpPost]
    [RequestSizeLimit(MultipartLimitBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MultipartLimitBytes)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status413PayloadTooLarge)]
    public async Task<IActionResult> Create(
        [FromForm] CreateAttachmentForm form,
        CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        if (form.File is null || form.File.Length == 0)
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("FILE_REQUIRED", "File is required.")));
        }

        if (form.File.Length > AttachmentContentTypes.MaxSizeBytes)
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("FILE_TOO_LARGE", "File exceeds the 5 MB limit.")));
        }

        await using var stream = form.File.OpenReadStream();
        var result = await createAttachment.ExecuteAsync(
            new CreateAttachmentInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = form.VehicleId,
                Type = form.Type ?? string.Empty,
                RelatedEntityType = form.RelatedEntityType,
                RelatedEntityId = form.RelatedEntityId,
                ContentType = form.File.ContentType ?? string.Empty,
                SizeBytes = form.File.Length,
                Content = stream
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Attachment);
    }

    /// <summary>Returns attachment metadata and a short-lived read URL.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await getAttachment.ExecuteAsync(
            new GetAttachmentInput
            {
                ClerkUserId = identity.ClerkUserId,
                AttachmentId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(result.Data!.Attachment));
    }

    /// <summary>
    /// Streams attachment bytes for the local storage provider (token-gated).
    /// Cloud providers return signed blob URLs from GET /attachments/{id} instead.
    /// </summary>
    [HttpGet("{id:guid}/content")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetContent(
        Guid id,
        [FromQuery] string token,
        CancellationToken cancellationToken)
    {
        var result = await getAttachmentContent.ExecuteAsync(
            new GetAttachmentContentInput
            {
                AttachmentId = id,
                Token = token ?? string.Empty
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        var payload = result.Data!;
        return File(payload.Content, payload.ContentType, payload.FileName);
    }

    /// <summary>Soft-deletes attachment metadata and removes the stored object.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var identity = identityResolver.Resolve(User);
        if (identity is null)
        {
            return UnauthorizedResult();
        }

        var result = await deleteAttachment.ExecuteAsync(
            new DeleteAttachmentInput
            {
                ClerkUserId = identity.ClerkUserId,
                AttachmentId = id
            },
            cancellationToken);

        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(Result<object>.Success());
    }

    private static IActionResult CreatedResult(object data)
    {
        var response = ApiResponse.From(data, Array.Empty<Message>(), StatusCodes.Status201Created);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
    }

    private static IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));
}
