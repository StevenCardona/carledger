using CarLedger.WebServices.Application.IncomeSchedules.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;

/// <summary>
/// Creates a recurring income template. Incomes are generated later by
/// <c>IGenerateIncomeSchedulesUseCase</c> (daily job).
/// </summary>
public sealed class CreateIncomeScheduleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<IncomeSchedule> scheduleRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<CreateIncomeScheduleInput> validator) : ICreateIncomeScheduleUseCase
{
    public async Task<Result<CreateIncomeScheduleOutput>> ExecuteAsync(
        CreateIncomeScheduleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateIncomeScheduleOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreateIncomeScheduleOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return Result<CreateIncomeScheduleOutput>.Failure(denial.Status, denial.Message);
        }

        var schedule = new IncomeSchedule
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            Status = IncomeScheduleStatuses.Active,
            CreatedByUserId = profile.Data.Id
        };
        var rule = IncomeScheduleWriter.Apply(schedule, input);
        if (rule is not null)
        {
            return Result<CreateIncomeScheduleOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        scheduleRepository.Add(schedule);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateIncomeScheduleOutput>.Success(new CreateIncomeScheduleOutput
        {
            Schedule = IncomeScheduleMapper.ToItem(schedule)
        });
    }
}