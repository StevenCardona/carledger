using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People.UseCases.InactivatePerson;

/// <summary>
/// Marks a person Inactive and ends their current assignments today. The person and the history stay (KB §9).
/// "Cliente ocasional" cannot be inactivated (409).
/// </summary>
public class InactivatePersonUseCase(
    IRepository<Person> people,
    IRepository<DriverAssignment> assignments,
    IRepository<FixedQuota> fixedQuotas,
    IUnitOfWork unitOfWork,
    PersonDetailReader detailReader)
{
    public async Task<Result<PersonDetailOutput>> ExecuteAsync(Guid actorId, Guid personId, CancellationToken cancellationToken)
    {
        Person? person = await people.GetByIdAsync(personId, cancellationToken);
        if (person is null || person.UserId != actorId)
        {
            return Result<PersonDetailOutput>.Failure(PersonErrors.NotFound());
        }

        if (person.IsGenericClient)
        {
            return Result<PersonDetailOutput>.Failure(PersonErrors.GenericLocked());
        }

        person.Status = PersonStatus.Inactive;

        DateOnly today = BogotaClock.Today();
        List<Guid> currentIds = await assignments.Query()
            .Where(assignment => assignment.PersonId == personId && assignment.ValidTo == null)
            .Select(assignment => assignment.Id)
            .ToListAsync(cancellationToken);
        foreach (Guid assignmentId in currentIds)
        {
            // GetByIdAsync gives the tracked entity, so the change is saved without Update.
            DriverAssignment assignment = (await assignments.GetByIdAsync(assignmentId, cancellationToken))!;
            assignment.ValidTo = today;
        }

        // Their quotas end today (KB §9); what they owe stays visible until it is paid or written off.
        List<Guid> quotaIds = await fixedQuotas.Query()
            .Where(quota => quota.PersonId == personId && quota.Status != QuotaStatus.Ended)
            .Select(quota => quota.Id)
            .ToListAsync(cancellationToken);
        foreach (Guid quotaId in quotaIds)
        {
            FixedQuota quota = (await fixedQuotas.GetByIdAsync(quotaId, cancellationToken))!;
            bool endsLater = quota.EndDate is null || quota.EndDate > today;
            if (endsLater)
            {
                quota.EndDate = today < quota.StartDate ? quota.StartDate : today;
            }

            quota.Status = QuotaStatus.Ended;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        PersonDetailOutput output = (await detailReader.ReadAsync(actorId, personId, cancellationToken))!;

        return Result<PersonDetailOutput>.Success(output);
    }
}
