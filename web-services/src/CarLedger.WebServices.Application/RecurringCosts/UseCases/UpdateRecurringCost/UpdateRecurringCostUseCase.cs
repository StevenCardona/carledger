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

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;

public sealed class UpdateRecurringCostUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<RecurringCost> recurringCostRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdateRecurringCostInput> validator) : IUpdateRecurringCostUseCase
{
    public async Task<Result<UpdateRecurringCostOutput>> ExecuteAsync(
        UpdateRecurringCostInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateRecurringCostOutput>.Failure(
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
            return Result<UpdateRecurringCostOutput>.Failure(profile.Status, profile.Messages);
        }

        var cost = await recurringCostRepository.GetByIdAsync(input.RecurringCostId, cancellationToken);
        if (cost is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            cost.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        cost.Category = RecurringCostCategories.Normalize(input.Category);
        cost.EstimatedAmount = new Money(
            input.EstimatedAmount,
            string.IsNullOrWhiteSpace(input.Currency)
                ? Money.DefaultCurrency
                : input.Currency);
        cost.DueDate = input.DueDate;
        cost.Frequency = RecurringCostFrequencies.Normalize(input.Frequency);

        recurringCostRepository.Update(cost);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UpdateRecurringCostOutput>.Success(new UpdateRecurringCostOutput
        {
            RecurringCost = RecurringCostMapper.ToItem(cost)
        });
    }

    private static Result<UpdateRecurringCostOutput> NotFound() =>
        Result<UpdateRecurringCostOutput>.Failure(
            ResultStatus.NotFound,
            new Message("RECURRING_COST_NOT_FOUND", "Recurring cost was not found."));
}
