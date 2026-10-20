using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;

public sealed class ListVehiclesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IValidator<ListVehiclesInput> validator) : IListVehiclesUseCase
{
    public async Task<Result<ListVehiclesOutput>> ExecuteAsync(
        ListVehiclesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehiclesOutput>.Failure(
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
            return Result<ListVehiclesOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            profile.Data!.Id,
            cancellationToken);

        if (ownerships.Count == 0)
        {
            return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = [] });
        }

        var vehicleIds = ownerships.Select(ownership => ownership.VehicleId).ToHashSet();
        var vehicles = await vehicleReadRepository.ListAsync(
            vehicle => vehicleIds.Contains(vehicle.Id) && vehicle.Status == VehicleStatuses.Active,
            cancellationToken);

        var classIds = vehicles.Select(vehicle => vehicle.VehicleClassId).ToHashSet();
        var classes = await classReadRepository.ListAsync(
            item => classIds.Contains(item.Id),
            cancellationToken);
        var classesById = classes.ToDictionary(item => item.Id);

        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var items = new List<VehicleListItem>(vehicles.Count);

        foreach (var vehicle in vehicles.OrderBy(v => v.Plate, StringComparer.OrdinalIgnoreCase))
        {
            var names = await VehicleNaming.ResolveAsync(
                trimReadRepository,
                modelReadRepository,
                makeReadRepository,
                vehicle.TrimId,
                vehicle.MakeId,
                vehicle.ModelId,
                cancellationToken);
            classesById.TryGetValue(vehicle.VehicleClassId, out var vehicleClass);
            var periodSummary = await summaryCalculator.CalculateAsync(
                vehicle.Id,
                from,
                to,
                cancellationToken);
            items.Add(VehicleMapper.ToListItem(
                vehicle,
                names,
                vehicleClass?.Name ?? "Vehículo",
                vehicleClass?.Group ?? "light",
                MonthSummaryItem.FromPeriodSummary(periodSummary)));
        }

        return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = items });
    }
}
