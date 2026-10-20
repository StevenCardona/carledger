using CarLedger.WebServices.Application.RecurringCosts.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;

public sealed class CreateRecurringCostUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<RecurringCost> recurringCostRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateRecurringCostInput> validator) : ICreateRecurringCostUseCase
{
    public async Task<Result<CreateRecurringCostOutput>> ExecuteAsync(
        CreateRecurringCostInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateRecurringCostOutput>.Failure(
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
            return Result<CreateRecurringCostOutput>.Failure(profile.Status, profile.Messages);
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

        var cost = new RecurringCost
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            Category = RecurringCostCategories.Normalize(input.Category),
            EstimatedAmount = new Money(
                input.EstimatedAmount,
                string.IsNullOrWhiteSpace(input.Currency)
                    ? Money.DefaultCurrency
                    : input.Currency),
            DueDate = input.DueDate,
            Frequency = RecurringCostFrequencies.Normalize(input.Frequency)
        };

        recurringCostRepository.Add(cost);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateRecurringCostOutput>.Success(new CreateRecurringCostOutput
        {
            RecurringCost = RecurringCostMapper.ToItem(cost)
        });
    }

    private static Result<CreateRecurringCostOutput> NotFound() =>
        Result<CreateRecurringCostOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
