using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.DeleteAttachment;

public sealed class DeleteAttachmentUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Attachment> attachmentRepository,
    IUnitOfWork unitOfWork,
    IObjectStorage objectStorage,
    IValidator<DeleteAttachmentInput> validator) : IDeleteAttachmentUseCase
{
    public async Task<Result<DeleteAttachmentOutput>> ExecuteAsync(
        DeleteAttachmentInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteAttachmentOutput>.Failure(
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
            return Result<DeleteAttachmentOutput>.Failure(profile.Status, profile.Messages);
        }

        var attachment = await attachmentRepository.GetByIdAsync(input.AttachmentId, cancellationToken);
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

        await objectStorage.DeleteAsync(attachment.StorageKey, cancellationToken);
        attachmentRepository.Remove(attachment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteAttachmentOutput>.Success(new DeleteAttachmentOutput());
    }

    private static Result<DeleteAttachmentOutput> NotFound() =>
        Result<DeleteAttachmentOutput>.Failure(
            ResultStatus.NotFound,
            new Message("ATTACHMENT_NOT_FOUND", "Attachment was not found."));
}
