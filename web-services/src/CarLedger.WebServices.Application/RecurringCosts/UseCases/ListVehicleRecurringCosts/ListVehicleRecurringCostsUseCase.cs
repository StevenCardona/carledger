using CarLedger.WebServices.Application.RecurringCosts.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;

public sealed class ListVehicleRecurringCostsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<RecurringCost> recurringCostReadRepository,
    IValidator<ListVehicleRecurringCostsInput> validator) : IListVehicleRecurringCostsUseCase
{
    public async Task<Result<ListVehicleRecurringCostsOutput>> ExecuteAsync(
        ListVehicleRecurringCostsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleRecurringCostsOutput>.Failure(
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
            return Result<ListVehicleRecurringCostsOutput>.Failure(profile.Status, profile.Messages);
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

        var costs = await recurringCostReadRepository.ListAsync(
            cost => cost.VehicleId == input.VehicleId,
            cancellationToken);

        var mapped = costs
            .OrderBy(cost => cost.DueDate)
            .ThenBy(cost => cost.Category)
            .Select(RecurringCostMapper.ToItem)
            .ToArray();

        return Result<ListVehicleRecurringCostsOutput>.Success(
            new ListVehicleRecurringCostsOutput { Items = mapped });
    }

    private static Result<ListVehicleRecurringCostsOutput> NotFound() =>
        Result<ListVehicleRecurringCostsOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
