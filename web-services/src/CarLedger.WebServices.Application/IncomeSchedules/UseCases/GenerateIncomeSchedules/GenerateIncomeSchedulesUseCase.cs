using CarLedger.WebServices.Application.Incomes;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.GenerateIncomeSchedules;

/// <summary>
/// Generates the incomes of every active <see cref="IncomeSchedule"/> up to
/// <see cref="ColombiaCalendar.Today"/> (America/Bogota).
/// <para>
/// Scheduling: invoke once a day at 02:00 America/Bogota (Hangfire recurring job is optional).
/// It can also be triggered by hand through <c>POST /api/v1/admin/jobs/generate-income-schedules</c>
/// (X-Api-Key).
/// </para>
/// <para>
/// Idempotent: occurrences are derived from <c>starts_on</c> (daily: every day, skipping Sundays when
/// <c>include_sundays = false</c>; weekly: +7 days; monthly: +N months) and an income is only inserted
/// when no income exists yet for <c>(schedule_id, income_date)</c>, mirroring the unique index.
/// Running it twice in the same day inserts nothing the second time.
/// </para>
/// </summary>
public sealed class GenerateIncomeSchedulesUseCase(
    IRepository<IncomeSchedule> scheduleRepository,
    IRepository<Income> incomeRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache) : IGenerateIncomeSchedulesUseCase
{
    public async Task<Result<GenerateIncomeSchedulesOutput>> ExecuteAsync(
        GenerateIncomeSchedulesInput input,
        CancellationToken cancellationToken)
    {
        var asOf = input.AsOf ?? ColombiaCalendar.Today();

        var schedules = await scheduleRepository.ListAsync(
            schedule => schedule.Status == IncomeScheduleStatuses.Active && schedule.StartsOn <= asOf,
            cancellationToken);
        if (schedules.Count == 0)
        {
            return Result<GenerateIncomeSchedulesOutput>.Success(new GenerateIncomeSchedulesOutput
            {
                AsOf = asOf,
                SchedulesProcessed = 0,
                IncomesCreated = 0
            });
        }

        var scheduleIds = schedules.Select(schedule => schedule.Id).ToArray();
        var existing = await incomeRepository.ListAsync(
            income => income.ScheduleId != null && scheduleIds.Contains(income.ScheduleId.Value),
            cancellationToken);
        var existingKeys = existing
            .Select(income => (income.ScheduleId!.Value, income.EventDate))
            .ToHashSet();

        // Per vehicle: whether it still exists and its current activity (null for personal vehicles).
        var vehicleCache = new Dictionary<Guid, (bool Exists, Guid? ActivityId)>();
        var created = 0;
        var invalidations = new HashSet<(Guid VehicleId, Guid UserId)>();

        foreach (var schedule in schedules)
        {
            if (!vehicleCache.TryGetValue(schedule.VehicleId, out var vehicleInfo))
            {
                var vehicle = await vehicleReadRepository.GetByIdAsync(schedule.VehicleId, cancellationToken);
                if (vehicle is null)
                {
                    vehicleInfo = (false, null);
                }
                else
                {
                    var activity = await IncomeActivityResolver.ResolveAsync(
                        activityReadRepository,
                        schedule.VehicleId,
                        null,
                        cancellationToken);
                    vehicleInfo = (true, activity.Data);
                }

                vehicleCache[schedule.VehicleId] = vehicleInfo;
            }

            if (!vehicleInfo.Exists)
            {
                continue;
            }

            var activityId = vehicleInfo.ActivityId;
            DateOnly? lastProcessed = null;
            foreach (var date in Occurrences(schedule, asOf))
            {
                if (schedule.LastGeneratedOn is DateOnly generated && date <= generated)
                {
                    continue;
                }

                lastProcessed = date;

                if (schedule.Frequency == IncomeScheduleFrequencies.Daily
                    && !schedule.IncludeSundays
                    && date.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }

                if (!existingKeys.Add((schedule.Id, date)))
                {
                    continue;
                }

                incomeRepository.Add(new Income
                {
                    Id = Guid.NewGuid(),
                    VehicleId = schedule.VehicleId,
                    ActivityId = activityId,
                    Amount = new Money(schedule.Amount.Amount, schedule.Amount.Currency),
                    EventDate = date,
                    Period = schedule.Frequency,
                    Description = schedule.Description,
                    ScheduleId = schedule.Id,
                    CreatedByUserId = schedule.CreatedByUserId
                });
                created++;

                if (schedule.CreatedByUserId is Guid userId)
                {
                    invalidations.Add((schedule.VehicleId, userId));
                }
            }

            if (lastProcessed is not null)
            {
                schedule.LastGeneratedOn = lastProcessed;
                scheduleRepository.Update(schedule);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var (vehicleId, userId) in invalidations)
        {
            await summaryCache.InvalidateAsync(vehicleId, userId, cancellationToken);
        }

        return Result<GenerateIncomeSchedulesOutput>.Success(new GenerateIncomeSchedulesOutput
        {
            AsOf = asOf,
            SchedulesProcessed = schedules.Count,
            IncomesCreated = created
        });
    }

    /// <summary>Occurrence dates from <c>starts_on</c> up to <c>min(asOf, ends_on)</c>.</summary>
    private static IEnumerable<DateOnly> Occurrences(IncomeSchedule schedule, DateOnly asOf)
    {
        var limit = schedule.EndsOn is DateOnly endsOn && endsOn < asOf ? endsOn : asOf;

        for (var step = 0; ; step++)
        {
            var date = schedule.Frequency switch
            {
                IncomeScheduleFrequencies.Weekly => schedule.StartsOn.AddDays(7 * step),
                IncomeScheduleFrequencies.Monthly => schedule.StartsOn.AddMonths(step),
                _ => schedule.StartsOn.AddDays(step)
            };

            if (date > limit)
            {
                yield break;
            }

            yield return date;
        }
    }
}