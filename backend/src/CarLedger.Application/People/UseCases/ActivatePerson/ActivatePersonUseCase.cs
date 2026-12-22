using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;

namespace CarLedger.Application.People.UseCases.ActivatePerson;

/// <summary>
/// Makes an inactive person Active again; their ended assignments stay ended.
/// </summary>
public class ActivatePersonUseCase(
    IRepository<Person> people,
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

        person.Status = PersonStatus.Active;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        PersonDetailOutput output = (await detailReader.ReadAsync(actorId, personId, cancellationToken))!;

        return Result<PersonDetailOutput>.Success(output);
    }
}
