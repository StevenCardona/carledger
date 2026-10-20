using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;

public sealed class ListVehicleExpensesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IReadOnlyRepository<MaintenanceRecord> maintenanceReadRepository,
    IReadOnlyRepository<MaintenanceItem> itemReadRepository,
    IValidator<ListVehicleExpensesInput> validator) : IListVehicleExpensesUseCase
{
    public async Task<Result<ListVehicleExpensesOutput>> ExecuteAsync(
        ListVehicleExpensesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleExpensesOutput>.Failure(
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
            return Result<ListVehicleExpensesOutput>.Failure(profile.Status, profile.Messages);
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

        var expenses = await expenseReadRepository.ListAsync(
            expense =>
                expense.VehicleId == input.VehicleId
                && (input.From == null || expense.EventDate >= input.From)
                && (input.To == null || expense.EventDate <= input.To),
            cancellationToken);

        var categories = await categoryReadRepository.ListAsync(cancellationToken: cancellationToken);
        var categoryById = categories.ToDictionary(category => category.Id);

        var expenseIds = expenses.Select(expense => expense.Id).ToArray();
        var maintenanceRecords = expenseIds.Length == 0
            ? Array.Empty<MaintenanceRecord>()
            : await maintenanceReadRepository.ListAsync(
                record => expenseIds.Contains(record.ExpenseId),
                cancellationToken);
        var maintenanceByExpenseId = maintenanceRecords.ToDictionary(record => record.ExpenseId);

        var recordIds = maintenanceRecords.Select(record => record.Id).ToArray();
        var items = recordIds.Length == 0
            ? Array.Empty<MaintenanceItem>()
            : await itemReadRepository.ListAsync(
                item => recordIds.Contains(item.MaintenanceRecordId),
                cancellationToken);
        var itemsByRecordId = items
            .GroupBy(item => item.MaintenanceRecordId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<MaintenanceItem>)group.ToArray());

        var mapped = expenses
            .OrderByDescending(expense => expense.EventDate)
            .ThenByDescending(expense => expense.Odometer)
            .Select(expense =>
            {
                categoryById.TryGetValue(expense.CategoryId, out var category);
                category ??= new ExpenseCategory
                {
                    Id = expense.CategoryId,
                    Code = string.Empty,
                    Name = string.Empty,
                    Group = string.Empty
                };

                maintenanceByExpenseId.TryGetValue(expense.Id, out var maintenance);
                IReadOnlyList<MaintenanceItem> lines = Array.Empty<MaintenanceItem>();
                if (maintenance is not null)
                {
                    itemsByRecordId.TryGetValue(maintenance.Id, out var found);
                    lines = found ?? Array.Empty<MaintenanceItem>();
                }

                return ExpenseMapper.ToItem(expense, category, maintenance, lines);
            })
            .ToArray();

        return Result<ListVehicleExpensesOutput>.Success(
            new ListVehicleExpensesOutput { Items = mapped });
    }

    private static Result<ListVehicleExpensesOutput> NotFound() =>
        Result<ListVehicleExpensesOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
