using CarLedger.WebServices.Application.IncomeSchedules.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;

public sealed class ListVehicleIncomeSchedulesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<IncomeSchedule> scheduleReadRepository,
    IVehicleAccessService vehicleAccessService,
    IValidator<ListVehicleIncomeSchedulesInput> validator) : IListVehicleIncomeSchedulesUseCase
{
    public async Task<Result<ListVehicleIncomeSchedulesOutput>> ExecuteAsync(
        ListVehicleIncomeSchedulesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleIncomeSchedulesOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListVehicleIncomeSchedulesOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (denial is not null)
        {
            return Result<ListVehicleIncomeSchedulesOutput>.Failure(denial.Status, denial.Message);
        }

        var schedules = await scheduleReadRepository.ListAsync(
            schedule => schedule.VehicleId == input.VehicleId,
            cancellationToken);

        var items = schedules
            .OrderBy(schedule => schedule.Status == IncomeScheduleStatuses.Active ? 0 : 1)
            .ThenByDescending(schedule => schedule.StartsOn)
            .Select(IncomeScheduleMapper.ToItem)
            .ToArray();

        return Result<ListVehicleIncomeSchedulesOutput>.Success(
            new ListVehicleIncomeSchedulesOutput { Items = items });
    }
}