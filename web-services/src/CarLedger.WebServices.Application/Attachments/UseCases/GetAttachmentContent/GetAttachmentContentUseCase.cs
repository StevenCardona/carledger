using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;

public sealed class GetAttachmentContentUseCase(
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IAttachmentContentTokenService contentTokenService,
    IValidator<GetAttachmentContentInput> validator) : IGetAttachmentContentUseCase
{
    public async Task<Result<GetAttachmentContentOutput>> ExecuteAsync(
        GetAttachmentContentInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetAttachmentContentOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        if (!contentTokenService.TryValidate(input.Token, input.AttachmentId))
        {
            return Result<GetAttachmentContentOutput>.Failure(
                ResultStatus.Unauthorized,
                new Message("CONTENT_TOKEN_INVALID", "Content access token is invalid or expired."));
        }

        var attachment = await attachmentReadRepository.GetByIdAsync(input.AttachmentId, cancellationToken);
        if (attachment is null)
        {
            return Result<GetAttachmentContentOutput>.Failure(
                ResultStatus.NotFound,
                new Message("ATTACHMENT_NOT_FOUND", "Attachment was not found."));
        }

        var stream = await objectStorage.OpenReadAsync(attachment.StorageKey, cancellationToken);
        if (stream is null)
        {
            return Result<GetAttachmentContentOutput>.Failure(
                ResultStatus.NotFound,
                new Message("ATTACHMENT_CONTENT_MISSING", "Attachment file was not found in storage."));
        }

        var extension = GuessExtension(attachment.ContentType);
        return Result<GetAttachmentContentOutput>.Success(new GetAttachmentContentOutput
        {
            Content = stream,
            ContentType = attachment.ContentType ?? "application/octet-stream",
            FileName = $"{attachment.Id:N}{extension}"
        });
    }

    private static string GuessExtension(string? contentType) =>
        contentType?.ToLowerInvariant() switch
        {
            "image/jpeg" => ".jpg",
            "image/png" => ".png",
            "image/webp" => ".webp",
            "application/pdf" => ".pdf",
            _ => string.Empty
        };
}
