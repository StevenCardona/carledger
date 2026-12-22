using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.CreateFixedQuota;

/// <summary>
/// Configures a fixed quota once: from then on each quota is assumed paid on its due date.
/// </summary>
public class CreateFixedQuotaUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FixedQuota> fixedQuotas,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts,
    IUnitOfWork unitOfWork,
    FixedQuotaReader quotaReader)
{
    public const int MaxTotalQuotas = 1000;

    private const WeekDays MondayToSaturday = WeekDays.Monday | WeekDays.Tuesday | WeekDays.Wednesday
        | WeekDays.Thursday | WeekDays.Friday | WeekDays.Saturday;

    public async Task<Result<FixedQuotaOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CreateFixedQuotaInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        if (input.Direction is null)
        {
            return Fail(QuotaErrors.DirectionRequired());
        }

        Error? partyError = await QuotaParty.CheckAsync(
            people, expenseConcepts, actorId, input.Direction.Value, input.PersonId, input.CounterpartyName, input.ExpenseConceptId, cancellationToken);
        if (partyError is not null)
        {
            return Fail(partyError);
        }

        Error? planError = Validate(input);
        if (planError is not null)
        {
            return Fail(planError);
        }

        bool isDaily = input.Frequency == QuotaFrequency.Daily;
        WeekDays applicableDays = isDaily ? input.ApplicableDays ?? MondayToSaturday : MondayToSaturday;
        FixedQuota quota = new()
        {
            VehicleId = vehicleId,
            Direction = input.Direction.Value,
            Amount = input.Amount!.Value,
            Frequency = input.Frequency!.Value,
            ApplicableDays = applicableDays,
            StartDate = input.StartDate ?? BogotaClock.Today(),
            EndDate = input.EndDate,
            TotalQuotas = input.TotalQuotas,
            Status = QuotaStatus.Active
        };
        QuotaParty.CopyTo(quota, input.PersonId, input.CounterpartyName, input.ExpenseConceptId);

        fixedQuotas.Add(quota);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        FixedQuotaWithStanding saved = (await quotaReader.ReadOneAsync(actorId, quota.Id, cancellationToken))!;
        FixedQuotaOutput output = FixedQuotaReader.ToOutput(saved);

        return Result<FixedQuotaOutput>.Success(output);
    }

    public static bool IsInvalidTotal(int? totalQuotas)
    {
        bool isInvalid = totalQuotas is not null and (< 1 or > MaxTotalQuotas);

        return isInvalid;
    }

    private static Error? Validate(CreateFixedQuotaInput input)
    {
        if (!MovementAmount.IsValid(input.Amount))
        {
            return MovementErrors.InvalidAmount();
        }

        if (input.Frequency is null)
        {
            return QuotaErrors.FrequencyRequired();
        }

        bool hasNoDays = input.Frequency == QuotaFrequency.Daily && input.ApplicableDays == WeekDays.None;
        if (hasNoDays)
        {
            return QuotaErrors.DaysRequired();
        }

        DateOnly startDate = input.StartDate ?? BogotaClock.Today();
        bool isInvalidEnd = input.EndDate is not null && input.EndDate < startDate;
        if (isInvalidEnd)
        {
            return QuotaErrors.InvalidEndDate();
        }

        if (IsInvalidTotal(input.TotalQuotas))
        {
            return QuotaErrors.InvalidTotal();
        }

        return null;
    }

    private static Result<FixedQuotaOutput> Fail(Error error)
    {
        return Result<FixedQuotaOutput>.Failure(error);
    }
}
