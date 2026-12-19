using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.DeletePendingItem;

public sealed class DeletePendingItemUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<PendingItem> pendingItemRepository,
    IUnitOfWork unitOfWork,
    IValidator<DeletePendingItemInput> validator) : IDeletePendingItemUseCase
{
    public async Task<Result<DeletePendingItemOutput>> ExecuteAsync(
        DeletePendingItemInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeletePendingItemOutput>.Failure(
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
            return Result<DeletePendingItemOutput>.Failure(profile.Status, profile.Messages);
        }

        var item = await pendingItemRepository.GetByIdAsync(input.PendingItemId, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            item.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        pendingItemRepository.Remove(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeletePendingItemOutput>.Success(new DeletePendingItemOutput());
    }

    private static Result<DeletePendingItemOutput> NotFound() =>
        Result<DeletePendingItemOutput>.Failure(
            ResultStatus.NotFound,
            new Message("PENDING_ITEM_NOT_FOUND", "Pending item was not found."));
}
