using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;

public sealed class UpdatePendingItemUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IRepository<PendingItem> pendingItemRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdatePendingItemInput> validator) : IUpdatePendingItemUseCase
{
    public async Task<Result<UpdatePendingItemOutput>> ExecuteAsync(
        UpdatePendingItemInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdatePendingItemOutput>.Failure(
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
            return Result<UpdatePendingItemOutput>.Failure(profile.Status, profile.Messages);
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
        var vehicle = ownership is null
            ? null
            : await vehicleReadRepository.GetByIdAsync(item.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        if (item.Status == PendingItemStatuses.Done)
        {
            return Result<UpdatePendingItemOutput>.Failure(
                ResultStatus.Conflict,
                new Message("PENDING_ITEM_DONE", "A completed pending item cannot be edited."));
        }

        var conceptCode = ExpenseConceptCodes.Normalize(input.ConceptCode);
        item.ConceptCode = conceptCode;
        item.Title = !string.IsNullOrWhiteSpace(input.Title) ? input.Title.Trim() : null;
        item.DueDate = input.DueDate;
        item.DueOdometerKm = input.DueOdometerKm;
        item.RepeatEveryMonths = input.RepeatEveryMonths;
        item.RepeatEveryKm = input.RepeatEveryKm;
        item.EstimatedAmount = input.EstimatedAmount;
        item.NotifyDaysBefore = input.NotifyDaysBefore ?? PendingItemDefaults.NotifyDaysBefore;
        item.NotifyKmBefore = input.NotifyKmBefore ?? PendingItemDefaults.NotifyKmBefore;
        item.Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();

        pendingItemRepository.Update(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var projected = await PendingItemMapper.ProjectAsync(
            [item],
            [vehicle],
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        return Result<UpdatePendingItemOutput>.Success(new UpdatePendingItemOutput
        {
            PendingItem = projected[0]
        });
    }

    private static Result<UpdatePendingItemOutput> NotFound() =>
        Result<UpdatePendingItemOutput>.Failure(
            ResultStatus.NotFound,
            new Message("PENDING_ITEM_NOT_FOUND", "Pending item was not found."));
}
