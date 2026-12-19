using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;

/// <summary>
/// Plan items for the vehicle's class (the model plan replaces it) that do not have an open pending item
/// yet (design B-09, "Sugeridos para tu vehículo").
/// </summary>
public sealed class ListMaintenanceSuggestionsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<MaintenancePlan> planReadRepository,
    IReadOnlyRepository<MaintenancePlanItem> planItemReadRepository,
    IReadOnlyRepository<PendingItem> pendingItemReadRepository,
    IValidator<ListMaintenanceSuggestionsInput> validator) : IListMaintenanceSuggestionsUseCase
{
    public async Task<Result<ListMaintenanceSuggestionsOutput>> ExecuteAsync(
        ListMaintenanceSuggestionsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListMaintenanceSuggestionsOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListMaintenanceSuggestionsOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (denial is not null)
        {
            return Result<ListMaintenanceSuggestionsOutput>.Failure(denial.Status, denial.Message);
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<ListMaintenanceSuggestionsOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var plan = await MaintenancePlanSupport.FindForVehicleAsync(
            planReadRepository,
            vehicle,
            cancellationToken);
        if (plan is null)
        {
            return Result<ListMaintenanceSuggestionsOutput>.Success(
                new ListMaintenanceSuggestionsOutput { Items = [] });
        }

        var planId = plan.Id;
        var items = await planItemReadRepository.ListAsync(
            item => item.PlanId == planId,
            cancellationToken);
        var vehicleId = vehicle.Id;
        var pending = await pendingItemReadRepository.ListAsync(
            item => item.VehicleId == vehicleId && item.Status == PendingItemStatuses.Pending,
            cancellationToken);

        var suggestions = items
            .Where(item => !MaintenancePlanSupport.IsCovered(item, pending))
            .OrderBy(item => item.CreatedAt)
            .ThenBy(item => item.Label, StringComparer.OrdinalIgnoreCase)
            .Select(MaintenancePlanSupport.ToSuggestion)
            .ToArray();

        return Result<ListMaintenanceSuggestionsOutput>.Success(
            new ListMaintenanceSuggestionsOutput { Items = suggestions });
    }
}
