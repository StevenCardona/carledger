using CarLedger.WebServices.Application.IncomeSchedules.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;

/// <summary>Updates a schedule; <c>status = stopped</c> stops the generation of new incomes.</summary>
public sealed class UpdateIncomeScheduleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<IncomeSchedule> scheduleRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<UpdateIncomeScheduleInput> validator) : IUpdateIncomeScheduleUseCase
{
    public async Task<Result<UpdateIncomeScheduleOutput>> ExecuteAsync(
        UpdateIncomeScheduleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateIncomeScheduleOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<UpdateIncomeScheduleOutput>.Failure(profile.Status, profile.Messages);
        }

        var schedule = await scheduleRepository.GetByIdAsync(input.ScheduleId, cancellationToken);
        if (schedule is null)
        {
            return NotFound();
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            schedule.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return denial.Status == ResultStatus.NotFound
                ? NotFound()
                : Result<UpdateIncomeScheduleOutput>.Failure(denial.Status, denial.Message);
        }

        var rule = IncomeScheduleWriter.Apply(schedule, input);
        if (rule is not null)
        {
            return Result<UpdateIncomeScheduleOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        if (!string.IsNullOrWhiteSpace(input.Status))
        {
            schedule.Status = IncomeScheduleStatuses.Normalize(input.Status);
        }

        scheduleRepository.Update(schedule);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UpdateIncomeScheduleOutput>.Success(new UpdateIncomeScheduleOutput
        {
            Schedule = IncomeScheduleMapper.ToItem(schedule)
        });
    }

    private static Result<UpdateIncomeScheduleOutput> NotFound() =>
        Result<UpdateIncomeScheduleOutput>.Failure(
            ResultStatus.NotFound,
            new Message("INCOME_SCHEDULE_NOT_FOUND", "Income schedule was not found."));
}