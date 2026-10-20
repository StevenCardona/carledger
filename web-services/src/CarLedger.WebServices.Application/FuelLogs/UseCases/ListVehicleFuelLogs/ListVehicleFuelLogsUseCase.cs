using CarLedger.WebServices.Application.FuelLogs.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;

public sealed class ListVehicleFuelLogsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<FuelLog> fuelLogReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IValidator<ListVehicleFuelLogsInput> validator) : IListVehicleFuelLogsUseCase
{
    public async Task<Result<ListVehicleFuelLogsOutput>> ExecuteAsync(
        ListVehicleFuelLogsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleFuelLogsOutput>.Failure(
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
            return Result<ListVehicleFuelLogsOutput>.Failure(profile.Status, profile.Messages);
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

        var logs = await fuelLogReadRepository.ListAsync(
            log => log.VehicleId == input.VehicleId,
            cancellationToken);

        var expenseIds = logs.Select(log => log.ExpenseId).Distinct().ToArray();
        var expenses = expenseIds.Length == 0
            ? Array.Empty<Expense>()
            : await expenseReadRepository.ListAsync(
                expense => expenseIds.Contains(expense.Id),
                cancellationToken);
        var expenseById = expenses.ToDictionary(expense => expense.Id);

        var mapped = logs
            .Where(log => expenseById.ContainsKey(log.ExpenseId))
            .OrderByDescending(log => log.EventDate)
            .ThenByDescending(log => log.Odometer)
            .Select(log => FuelLogMapper.ToItem(log, expenseById[log.ExpenseId]))
            .ToArray();

        return Result<ListVehicleFuelLogsOutput>.Success(
            new ListVehicleFuelLogsOutput { Items = mapped });
    }

    private static Result<ListVehicleFuelLogsOutput> NotFound() =>
        Result<ListVehicleFuelLogsOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
