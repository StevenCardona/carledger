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

namespace CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;

public sealed class CreateExpenseUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<Expense> expenseRepository,
    IRepository<MaintenanceRecord> maintenanceRepository,
    IRepository<MaintenanceItem> itemRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IReadOnlyRepository<InsurancePolicy> policyReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<CreateExpenseInput> validator) : ICreateExpenseUseCase
{
    public async Task<Result<CreateExpenseOutput>> ExecuteAsync(
        CreateExpenseInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateExpenseOutput>.Failure(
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
            return Result<CreateExpenseOutput>.Failure(profile.Status, profile.Messages);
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

        var vehicle = await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var futureDate = VehicleEventGuards.RejectFutureDate(
            input.Date,
            "Expense date cannot be in the future.");
        if (futureDate is not null)
        {
            return Result<CreateExpenseOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.Odometer,
            vehicle.CurrentOdometer);
        if (odometerError is not null)
        {
            return Result<CreateExpenseOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        var resolved = await ExpenseConceptResolver.ResolveAsync(
            categoryReadRepository,
            input.ConceptCode,
            cancellationToken);
        if (!resolved.IsSuccess)
        {
            return Result<CreateExpenseOutput>.Failure(resolved.Status, resolved.Messages);
        }

        var category = resolved.Data!;

        if (input.AttachmentId is not null)
        {
            var attachment = await attachmentReadRepository.GetByIdAsync(
                input.AttachmentId.Value,
                cancellationToken);
            if (attachment is null || attachment.VehicleId != input.VehicleId)
            {
                return Result<CreateExpenseOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("ATTACHMENT_NOT_FOUND", "Attachment was not found."));
            }
        }

        var policyError = await ExpenseHealthFlags.ValidatePolicyAsync(
            policyReadRepository,
            input.PolicyId,
            input.VehicleId,
            cancellationToken);
        if (policyError is not null)
        {
            return Result<CreateExpenseOutput>.Failure(ResultStatus.ValidationError, policyError);
        }

        var expenseId = Guid.NewGuid();
        var expense = new Expense
        {
            Id = expenseId,
            VehicleId = input.VehicleId,
            CategoryId = category.Id,
            ConceptCode = ExpenseConceptCodes.Normalize(input.ConceptCode),
            Amount = new Money(
                input.Amount,
                string.IsNullOrWhiteSpace(input.Currency)
                    ? Money.DefaultCurrency
                    : input.Currency),
            EventDate = input.Date,
            Odometer = input.Odometer,
            Description = NormalizeOptional(input.Description),
            ProviderName = NormalizeOptional(input.ProviderName),
            CreatedByUserId = profile.Data!.Id,
            PaymentMethod = ExpensePaymentMethods.Normalize(input.PaymentMethod),
            AttachmentId = input.AttachmentId,
            PolicyId = input.PolicyId,
            IsCorrective = ExpenseHealthFlags.ResolveIsCorrective(input)
        };

        expenseRepository.Add(expense);

        if (input.Maintenance is not null)
        {
            ExpenseMaintenanceWriter.Add(
                maintenanceRepository,
                itemRepository,
                expenseId,
                input.Maintenance);
        }

        if (VehicleEventGuards.ApplyOdometerBump(vehicle, input.Odometer))
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(input.VehicleId, profile.Data.Id, cancellationToken);

        MaintenanceRecord? maintenance = null;
        IReadOnlyList<MaintenanceItem> lines = Array.Empty<MaintenanceItem>();
        if (input.Maintenance is not null)
        {
            var records = await maintenanceRepository.ListAsync(
                record => record.ExpenseId == expenseId,
                cancellationToken);
            maintenance = records.FirstOrDefault();
            if (maintenance is not null)
            {
                lines = await itemRepository.ListAsync(
                    item => item.MaintenanceRecordId == maintenance.Id,
                    cancellationToken);
            }
        }

        return Result<CreateExpenseOutput>.Success(new CreateExpenseOutput
        {
            Expense = ExpenseMapper.ToItem(expense, category, maintenance, lines)
        });
    }

    private static Result<CreateExpenseOutput> NotFound() =>
        Result<CreateExpenseOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
