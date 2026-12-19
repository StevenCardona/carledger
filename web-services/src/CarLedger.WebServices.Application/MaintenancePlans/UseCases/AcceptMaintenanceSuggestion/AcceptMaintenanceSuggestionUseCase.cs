using CarLedger.WebServices.Application.PendingItems;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;

/// <summary>
/// Turns a plan item into a pending item (design B-09): <c>due_odometer_km = last km (or current km) + interval_km</c>,
/// <c>repeat_every_km = interval_km</c>, <c>repeat_every_months = interval_months</c>.
/// </summary>
public sealed class AcceptMaintenanceSuggestionUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<MaintenancePlan> planReadRepository,
    IReadOnlyRepository<MaintenancePlanItem> planItemReadRepository,
    IRepository<PendingItem> pendingItemRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IUnitOfWork unitOfWork,
    IValidator<AcceptMaintenanceSuggestionInput> validator) : IAcceptMaintenanceSuggestionUseCase
{
    public async Task<Result<AcceptMaintenanceSuggestionOutput>> ExecuteAsync(
        AcceptMaintenanceSuggestionInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.ManagePending,
            cancellationToken);
        if (denial is not null)
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(denial.Status, denial.Message);
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var planItem = await planItemReadRepository.GetByIdAsync(input.PlanItemId, cancellationToken);
        var plan = planItem is null
            ? null
            : await planReadRepository.GetByIdAsync(planItem.PlanId, cancellationToken);
        if (planItem is null || plan is null || !MaintenancePlanSupport.Applies(plan, vehicle))
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(
                ResultStatus.NotFound,
                new Message("SUGGESTION_NOT_FOUND", "La sugerencia no existe para este vehículo."));
        }

        if (planItem.IntervalKm is null && planItem.IntervalMonths is null)
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("SUGGESTION_WITHOUT_INTERVAL", "La sugerencia no tiene un intervalo definido."));
        }

        var vehicleId = vehicle.Id;
        var openPending = await pendingItemRepository.ListAsync(
            item => item.VehicleId == vehicleId && item.Status == PendingItemStatuses.Pending,
            cancellationToken);
        if (MaintenancePlanSupport.IsCovered(planItem, openPending))
        {
            return Result<AcceptMaintenanceSuggestionOutput>.Failure(
                ResultStatus.Conflict,
                new Message("SUGGESTION_ALREADY_ADDED", "Este mantenimiento ya está en tus pendientes."));
        }

        var today = ColombiaCalendar.Today();
        int? dueKm = planItem.IntervalKm is { } intervalKm
            ? (input.LastOdometerKm ?? vehicle.CurrentOdometer) + intervalKm
            : null;
        // Design: "X km o Y meses" → both triggers; months-only items need a date to be valid.
        DateOnly? dueDate = planItem.IntervalMonths is { } intervalMonths
            ? today.AddMonths(intervalMonths)
            : null;

        var conceptCode = MaintenancePlanSupport.PendingConceptFor(planItem.ConceptCode);
        var pending = new PendingItem
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicle.Id,
            ConceptCode = conceptCode,
            Title = conceptCode == ExpenseConceptCodes.MaintenanceGeneral
                ? Truncate(planItem.Label, PendingItemDefaults.TitleMaxLength)
                : null,
            DueDate = dueDate,
            DueOdometerKm = dueKm,
            RepeatEveryKm = planItem.IntervalKm,
            RepeatEveryMonths = planItem.IntervalMonths,
            NotifyDaysBefore = PendingItemDefaults.NotifyDaysBefore,
            NotifyKmBefore = PendingItemDefaults.NotifyKmBefore,
            Notes = planItem.Notes,
            Status = PendingItemStatuses.Pending,
            PlanItemId = planItem.Id,
            CreatedByUserId = profile.Data.Id
        };

        pendingItemRepository.Add(pending);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var projected = await PendingItemMapper.ProjectAsync(
            [pending],
            [vehicle],
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        return Result<AcceptMaintenanceSuggestionOutput>.Success(new AcceptMaintenanceSuggestionOutput
        {
            PendingItem = projected[0]
        });
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}
