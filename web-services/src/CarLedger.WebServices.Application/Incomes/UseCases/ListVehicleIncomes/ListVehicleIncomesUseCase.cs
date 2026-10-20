using CarLedger.WebServices.Application.Incomes.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;

public sealed class ListVehicleIncomesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Income> incomeReadRepository,
    IValidator<ListVehicleIncomesInput> validator) : IListVehicleIncomesUseCase
{
    public async Task<Result<ListVehicleIncomesOutput>> ExecuteAsync(
        ListVehicleIncomesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleIncomesOutput>.Failure(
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
            return Result<ListVehicleIncomesOutput>.Failure(profile.Status, profile.Messages);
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

        var incomes = await incomeReadRepository.ListAsync(
            income =>
                income.VehicleId == input.VehicleId
                && (input.From == null || income.EventDate >= input.From)
                && (input.To == null || income.EventDate <= input.To),
            cancellationToken);

        var mapped = incomes
            .OrderByDescending(income => income.EventDate)
            .ThenByDescending(income => income.Odometer ?? int.MinValue)
            .Select(IncomeMapper.ToItem)
            .ToArray();

        return Result<ListVehicleIncomesOutput>.Success(
            new ListVehicleIncomesOutput { Items = mapped });
    }

    private static Result<ListVehicleIncomesOutput> NotFound() =>
        Result<ListVehicleIncomesOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
