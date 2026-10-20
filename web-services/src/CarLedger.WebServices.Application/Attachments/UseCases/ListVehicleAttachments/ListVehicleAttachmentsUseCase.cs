using CarLedger.WebServices.Application.Attachments.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;

public sealed class ListVehicleAttachmentsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IValidator<ListVehicleAttachmentsInput> validator) : IListVehicleAttachmentsUseCase
{
    public async Task<Result<ListVehicleAttachmentsOutput>> ExecuteAsync(
        ListVehicleAttachmentsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleAttachmentsOutput>.Failure(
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
            return Result<ListVehicleAttachmentsOutput>.Failure(profile.Status, profile.Messages);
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

        var attachments = await attachmentReadRepository.ListAsync(
            attachment => attachment.VehicleId == input.VehicleId,
            cancellationToken);

        var items = new List<AttachmentItem>(attachments.Count);
        foreach (var attachment in attachments
                     .OrderByDescending(item => item.CreatedAt)
                     .ThenByDescending(item => item.Id))
        {
            var url = await objectStorage.CreateReadUrlAsync(
                new ObjectReadUrlRequest
                {
                    StorageKey = attachment.StorageKey,
                    AttachmentId = attachment.Id,
                    Ttl = TimeSpan.FromMinutes(AttachmentContentTypes.PresignMinutes)
                },
                cancellationToken);
            items.Add(AttachmentMapper.ToItem(attachment, url));
        }

        return Result<ListVehicleAttachmentsOutput>.Success(
            new ListVehicleAttachmentsOutput { Items = items });
    }

    private static Result<ListVehicleAttachmentsOutput> NotFound() =>
        Result<ListVehicleAttachmentsOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
