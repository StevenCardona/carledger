using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;

public sealed class DeleteExpenseUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Expense> expenseRepository,
    IRepository<MaintenanceRecord> maintenanceRepository,
    IRepository<MaintenanceItem> itemRepository,
    IRepository<FuelLog> fuelLogRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<DeleteExpenseInput> validator) : IDeleteExpenseUseCase
{
    public async Task<Result<DeleteExpenseOutput>> ExecuteAsync(
        DeleteExpenseInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteExpenseOutput>.Failure(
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
            return Result<DeleteExpenseOutput>.Failure(profile.Status, profile.Messages);
        }

        var expense = await expenseRepository.GetByIdAsync(input.ExpenseId, cancellationToken);
        if (expense is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            expense.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        await ExpenseMaintenanceWriter.SoftDeleteForExpenseAsync(
            maintenanceRepository,
            itemRepository,
            expense.Id,
            cancellationToken);

        var fuelLogs = await fuelLogRepository.ListAsync(
            log => log.ExpenseId == expense.Id,
            cancellationToken);
        foreach (var fuelLog in fuelLogs)
        {
            fuelLogRepository.Remove(fuelLog);
        }

        expenseRepository.Remove(expense);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(expense.VehicleId, profile.Data.Id, cancellationToken);

        return Result<DeleteExpenseOutput>.Success(new DeleteExpenseOutput());
    }

    private static Result<DeleteExpenseOutput> NotFound() =>
        Result<DeleteExpenseOutput>.Failure(
            ResultStatus.NotFound,
            new Message("EXPENSE_NOT_FOUND", "Expense was not found."));
}
