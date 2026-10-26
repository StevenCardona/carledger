using CarLedger.WebServices.Application.Expenses;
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

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;

/// <summary>Closes the cycle (design UX-06): optional expense, done status, next occurrence.</summary>
public sealed class CompletePendingItemUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IRepository<PendingItem> pendingItemRepository,
    IRepository<Expense> expenseRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<CompletePendingItemInput> validator) : ICompletePendingItemUseCase
{
    public async Task<Result<CompletePendingItemOutput>> ExecuteAsync(
        CompletePendingItemInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CompletePendingItemOutput>.Failure(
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
            return Result<CompletePendingItemOutput>.Failure(profile.Status, profile.Messages);
        }

        var item = await pendingItemRepository.GetByIdAsync(input.PendingItemId, cancellationToken);
        if (item is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            item.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        var vehicle = ownership is null
            ? null
            : await vehicleRepository.GetByIdAsync(item.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        if (item.Status == PendingItemStatuses.Done)
        {
            return Result<CompletePendingItemOutput>.Failure(
                ResultStatus.Conflict,
                new Message("PENDING_ITEM_DONE", "The pending item is already completed."));
        }

        var futureDate = VehicleEventGuards.RejectFutureDate(
            input.Date,
            "La fecha no puede ser futura.");
        if (futureDate is not null)
        {
            return Result<CompletePendingItemOutput>.Failure(ResultStatus.ValidationError, futureDate);
        }

        var odometerError = VehicleEventGuards.RejectOdometerRegression(
            input.OdometerKm,
            vehicle.CurrentOdometer);
        if (odometerError is not null)
        {
            return Result<CompletePendingItemOutput>.Failure(ResultStatus.ValidationError, odometerError);
        }

        Expense? expense = null;
        ExpenseCategory? category = null;

        if (input.ExistingExpenseId is { } existingExpenseId)
        {
            expense = await expenseRepository.GetByIdAsync(existingExpenseId, cancellationToken);
            if (expense is null || expense.VehicleId != item.VehicleId)
            {
                return Result<CompletePendingItemOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("EXPENSE_NOT_FOUND", "Expense was not found."));
            }

            category = await categoryReadRepository.GetByIdAsync(expense.CategoryId, cancellationToken);
        }
        else if (input.Amount is { } amount)
        {
            var resolved = await ExpenseConceptResolver.ResolveAsync(
                categoryReadRepository,
                item.ConceptCode,
                cancellationToken);
            if (!resolved.IsSuccess)
            {
                return Result<CompletePendingItemOutput>.Failure(resolved.Status, resolved.Messages);
            }

            category = resolved.Data!;
            expense = new Expense
            {
                Id = Guid.NewGuid(),
                VehicleId = item.VehicleId,
                CategoryId = category.Id,
                ConceptCode = item.ConceptCode,
                Amount = new Money(amount, Money.DefaultCurrency),
                EventDate = input.Date,
                Odometer = input.OdometerKm ?? vehicle.CurrentOdometer,
                Description = string.IsNullOrWhiteSpace(item.Title) ? null : item.Title,
                ProviderName = string.IsNullOrWhiteSpace(input.ProviderName) ? null : input.ProviderName.Trim()
            };
            expenseRepository.Add(expense);
        }

        var vehicleChanged = false;
        if (input.OdometerKm is { } odometerKm)
        {
            vehicleChanged = VehicleEventGuards.ApplyOdometerBump(vehicle, odometerKm);
        }

        item.Status = PendingItemStatuses.Done;
        item.CompletedAt = DateTimeOffset.UtcNow;
        item.CompletedExpenseId = expense?.Id;
        pendingItemRepository.Update(item);

        PendingItem? next = null;
        if (item.RepeatEveryMonths is not null || item.RepeatEveryKm is not null)
        {
            next = BuildNext(item, input, vehicle, profile.Data.Id);
            if (next is not null)
            {
                pendingItemRepository.Add(next);
            }
        }

        if (vehicleChanged)
        {
            vehicleRepository.Update(vehicle);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(item.VehicleId, profile.Data.Id, cancellationToken);

        var toProject = new List<PendingItem> { item };
        if (next is not null)
        {
            toProject.Add(next);
        }

        var projected = await PendingItemMapper.ProjectAsync(
            toProject,
            [vehicle],
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        var completedItem = projected.First(projectedItem => projectedItem.Id == item.Id);
        var nextItem = next is null
            ? null
            : projected.First(projectedItem => projectedItem.Id == next.Id);

        return Result<CompletePendingItemOutput>.Success(new CompletePendingItemOutput
        {
            CompletedItem = completedItem,
            Expense = expense is null || category is null
                ? null
                : ExpenseMapper.ToItem(expense, category, null, Array.Empty<MaintenanceItem>()),
            NextItem = nextItem
        });
    }

    private static PendingItem? BuildNext(
        PendingItem item,
        CompletePendingItemInput input,
        Vehicle vehicle,
        Guid userId)
    {
        DateOnly? dueDate = null;
        if (item.RepeatEveryMonths is { } months)
        {
            dueDate = (item.DueDate ?? input.Date).AddMonths(months);
        }

        int? dueKm = null;
        if (item.RepeatEveryKm is { } repeatKm)
        {
            dueKm = (input.OdometerKm ?? vehicle.CurrentOdometer) + repeatKm;
        }

        if (dueDate is null && dueKm is null)
        {
            return null;
        }

        return new PendingItem
        {
            Id = Guid.NewGuid(),
            VehicleId = item.VehicleId,
            ConceptCode = item.ConceptCode,
            Title = item.Title,
            DueDate = dueDate,
            DueOdometerKm = dueKm,
            RepeatEveryMonths = item.RepeatEveryMonths,
            RepeatEveryKm = item.RepeatEveryKm,
            EstimatedAmount = item.EstimatedAmount,
            NotifyDaysBefore = item.NotifyDaysBefore,
            NotifyKmBefore = item.NotifyKmBefore,
            Notes = item.Notes,
            Status = PendingItemStatuses.Pending,
            PlanItemId = item.PlanItemId,
            CreatedByUserId = userId
        };
    }

    private static Result<CompletePendingItemOutput> NotFound() =>
        Result<CompletePendingItemOutput>.Failure(
            ResultStatus.NotFound,
            new Message("PENDING_ITEM_NOT_FOUND", "Pending item was not found."));
}
