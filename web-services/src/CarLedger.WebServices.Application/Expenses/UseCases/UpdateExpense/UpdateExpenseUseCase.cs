using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;

public sealed class UpdateExpenseUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Expense> expenseRepository,
    IRepository<MaintenanceRecord> maintenanceRepository,
    IRepository<MaintenanceItem> itemRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<UpdateExpenseInput> validator) : IUpdateExpenseUseCase
{
    public async Task<Result<UpdateExpenseOutput>> ExecuteAsync(
        UpdateExpenseInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateExpenseOutput>.Failure(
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
            return Result<UpdateExpenseOutput>.Failure(profile.Status, profile.Messages);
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

        var vehicle = await vehicleRepository.GetByIdAsync(expense.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var today = ColombiaCalendar.Today();
        if (input.Date > today)
        {
            return Result<UpdateExpenseOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("DATE_IN_FUTURE", "Expense date cannot be in the future."));
        }

        if (input.Odometer < vehicle.CurrentOdometer && input.Odometer != expense.Odometer)
        {
            return Result<UpdateExpenseOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ODOMETER_REGRESSION",
                    "Odometer cannot be less than the vehicle current odometer."));
        }

        var category = await categoryReadRepository.GetByIdAsync(input.CategoryId, cancellationToken);
        if (category is null)
        {
            return Result<UpdateExpenseOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("CATEGORY_NOT_FOUND", "Expense category was not found."));
        }

        if (input.AttachmentId is not null)
        {
            var attachment = await attachmentReadRepository.GetByIdAsync(
                input.AttachmentId.Value,
                cancellationToken);
            if (attachment is null || attachment.VehicleId != expense.VehicleId)
            {
                return Result<UpdateExpenseOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("ATTACHMENT_NOT_FOUND", "Attachment was not found."));
            }
        }

        expense.CategoryId = input.CategoryId;
        expense.Amount = new Money(
            input.Amount,
            string.IsNullOrWhiteSpace(input.Currency)
                ? Money.DefaultCurrency
                : input.Currency);
        expense.EventDate = input.Date;
        expense.Odometer = input.Odometer;
        expense.Description = NormalizeOptional(input.Description);
        expense.ProviderName = NormalizeOptional(input.ProviderName);
        expense.PaymentMethod = ExpensePaymentMethods.Normalize(input.PaymentMethod);
        expense.AttachmentId = input.AttachmentId;
        expenseRepository.Update(expense);

        await ExpenseMaintenanceWriter.ReplaceAsync(
            maintenanceRepository,
            itemRepository,
            expense.Id,
            input.Maintenance,
            cancellationToken);

        if (input.Odometer > vehicle.CurrentOdometer)
        {
            vehicle.CurrentOdometer = input.Odometer;
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(expense.VehicleId, cancellationToken);

        var records = await maintenanceRepository.ListAsync(
            record => record.ExpenseId == expense.Id,
            cancellationToken);
        var maintenance = records.FirstOrDefault();
        IReadOnlyList<MaintenanceItem> lines = Array.Empty<MaintenanceItem>();
        if (maintenance is not null)
        {
            lines = await itemRepository.ListAsync(
                item => item.MaintenanceRecordId == maintenance.Id,
                cancellationToken);
        }

        return Result<UpdateExpenseOutput>.Success(new UpdateExpenseOutput
        {
            Expense = ExpenseMapper.ToItem(expense, category, maintenance, lines)
        });
    }

    private static Result<UpdateExpenseOutput> NotFound() =>
        Result<UpdateExpenseOutput>.Failure(
            ResultStatus.NotFound,
            new Message("EXPENSE_NOT_FOUND", "Expense was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
