using CarLedger.WebServices.Application.Attachments.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Attachments;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;

public sealed class CreateAttachmentUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IRepository<Attachment> attachmentRepository,
    IUnitOfWork unitOfWork,
    IObjectStorage objectStorage,
    IValidator<CreateAttachmentInput> validator) : ICreateAttachmentUseCase
{
    public async Task<Result<CreateAttachmentOutput>> ExecuteAsync(
        CreateAttachmentInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateAttachmentOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        await using var ownedBuffer = await BufferIfNeededAsync(input.Content, cancellationToken);
        var content = ownedBuffer ?? input.Content;
        if (content.CanSeek)
        {
            content.Position = 0;
        }

        var detectedContentType = await AttachmentContentSniffer.DetectAsync(content, cancellationToken);
        if (detectedContentType is null || !AttachmentContentTypes.IsAllowed(detectedContentType))
        {
            return Result<CreateAttachmentOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "CONTENT_TYPE_INVALID",
                    "File content must be image/jpeg, image/png, image/webp, or application/pdf."));
        }

        var attachmentType = AttachmentTypes.Normalize(input.Type);
        if (attachmentType == AttachmentTypes.VehiclePhoto
            && !AttachmentContentTypes.IsImage(detectedContentType))
        {
            return Result<CreateAttachmentOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "CONTENT_TYPE_INVALID",
                    "Vehicle photo must be image/jpeg, image/png, or image/webp."));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreateAttachmentOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var attachmentId = Guid.NewGuid();
        var storageKey = $"attachments/{input.VehicleId:D}/{attachmentId:D}";
        var contentType = detectedContentType;

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        await objectStorage.PutAsync(storageKey, content, contentType, cancellationToken);

        var attachment = new Attachment
        {
            Id = attachmentId,
            VehicleId = input.VehicleId,
            AttachmentType = attachmentType,
            StorageKey = storageKey,
            ContentType = contentType,
            SizeBytes = input.SizeBytes,
            RelatedEntityType = NormalizeOptional(input.RelatedEntityType),
            RelatedEntityId = input.RelatedEntityId
        };

        attachmentRepository.Add(attachment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var url = await objectStorage.CreateReadUrlAsync(
            new ObjectReadUrlRequest
            {
                StorageKey = storageKey,
                AttachmentId = attachmentId,
                Ttl = TimeSpan.FromMinutes(AttachmentContentTypes.PresignMinutes)
            },
            cancellationToken);

        return Result<CreateAttachmentOutput>.Success(new CreateAttachmentOutput
        {
            Attachment = AttachmentMapper.ToItem(attachment, url)
        });
    }

    private static Result<CreateAttachmentOutput> NotFound() =>
        Result<CreateAttachmentOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Returns a disposable buffer when the upload stream is not seekable; otherwise null.</summary>
    private static async Task<MemoryStream?> BufferIfNeededAsync(
        Stream content,
        CancellationToken cancellationToken)
    {
        if (content.CanSeek)
        {
            return null;
        }

        var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        buffer.Position = 0;
        return buffer;
    }
}
