using CarLedger.WebServices.Application.Attachments.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;

public sealed class GetAttachmentUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IValidator<GetAttachmentInput> validator) : IGetAttachmentUseCase
{
    public async Task<Result<GetAttachmentOutput>> ExecuteAsync(
        GetAttachmentInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetAttachmentOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<GetAttachmentOutput>.Failure(profile.Status, profile.Messages);
        }

        var attachment = await attachmentReadRepository.GetByIdAsync(input.AttachmentId, cancellationToken);
        if (attachment is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            attachment.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var url = await objectStorage.CreateReadUrlAsync(
            new ObjectReadUrlRequest
            {
                StorageKey = attachment.StorageKey,
                AttachmentId = attachment.Id,
                Ttl = TimeSpan.FromMinutes(AttachmentContentTypes.PresignMinutes)
            },
            cancellationToken);

        return Result<GetAttachmentOutput>.Success(new GetAttachmentOutput
        {
            Attachment = AttachmentMapper.ToItem(attachment, url)
        });
    }

    private static Result<GetAttachmentOutput> NotFound() =>
        Result<GetAttachmentOutput>.Failure(
            ResultStatus.NotFound,
            new Message("ATTACHMENT_NOT_FOUND", "Attachment was not found."));
}
