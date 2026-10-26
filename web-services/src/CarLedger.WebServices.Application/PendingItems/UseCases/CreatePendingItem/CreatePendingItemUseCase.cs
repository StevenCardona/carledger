using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CreatePendingItem;

public sealed class CreatePendingItemUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IRepository<PendingItem> pendingItemRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreatePendingItemInput> validator) : ICreatePendingItemUseCase
{
    public async Task<Result<CreatePendingItemOutput>> ExecuteAsync(
        CreatePendingItemInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreatePendingItemOutput>.Failure(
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
            return Result<CreatePendingItemOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        var vehicle = ownership is null
            ? null
            : await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<CreatePendingItemOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var conceptCode = ExpenseConceptCodes.Normalize(input.ConceptCode);
        var item = new PendingItem
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicle.Id,
            ConceptCode = conceptCode,
            Title = conceptCode == ExpenseConceptCodes.Other || !string.IsNullOrWhiteSpace(input.Title)
                ? input.Title!.Trim()
                : null,
            DueDate = input.DueDate,
            DueOdometerKm = input.DueOdometerKm,
            RepeatEveryMonths = input.RepeatEveryMonths,
            RepeatEveryKm = input.RepeatEveryKm,
            EstimatedAmount = input.EstimatedAmount,
            NotifyDaysBefore = input.NotifyDaysBefore ?? PendingItemDefaults.NotifyDaysBefore,
            NotifyKmBefore = input.NotifyKmBefore ?? PendingItemDefaults.NotifyKmBefore,
            Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim(),
            Status = PendingItemStatuses.Pending,
            CreatedByUserId = profile.Data.Id
        };

        pendingItemRepository.Add(item);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var projected = await PendingItemMapper.ProjectAsync(
            [item],
            [vehicle],
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        return Result<CreatePendingItemOutput>.Success(new CreatePendingItemOutput
        {
            PendingItem = projected[0]
        });
    }
}
