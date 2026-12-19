using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.DeleteIncomeSchedule;

/// <summary>Soft-deletes a schedule. Incomes already generated are kept (their <c>schedule_id</c> stays as history).</summary>
public sealed class DeleteIncomeScheduleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<IncomeSchedule> scheduleRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<DeleteIncomeScheduleInput> validator) : IDeleteIncomeScheduleUseCase
{
    public async Task<Result<DeleteIncomeScheduleOutput>> ExecuteAsync(
        DeleteIncomeScheduleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteIncomeScheduleOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<DeleteIncomeScheduleOutput>.Failure(profile.Status, profile.Messages);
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
                : Result<DeleteIncomeScheduleOutput>.Failure(denial.Status, denial.Message);
        }

        scheduleRepository.Remove(schedule);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteIncomeScheduleOutput>.Success(
            new DeleteIncomeScheduleOutput { ScheduleId = schedule.Id });
    }

    private static Result<DeleteIncomeScheduleOutput> NotFound() =>
        Result<DeleteIncomeScheduleOutput>.Failure(
            ResultStatus.NotFound,
            new Message("INCOME_SCHEDULE_NOT_FOUND", "Income schedule was not found."));
}