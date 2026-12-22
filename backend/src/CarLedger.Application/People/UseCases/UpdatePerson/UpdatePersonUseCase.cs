using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Database.Shared.Security;
using CarLedger.Models.People;

namespace CarLedger.Application.People.UseCases.UpdatePerson;

/// <summary>
/// Edits a person: every field is replaced. "Cliente ocasional" cannot be edited (409).
/// </summary>
public class UpdatePersonUseCase(
    IRepository<Person> people,
    IUnitOfWork unitOfWork,
    DataProtector protector,
    PersonDetailReader detailReader)
{
    public async Task<Result<PersonDetailOutput>> ExecuteAsync(Guid actorId, Guid personId, PersonInput input, CancellationToken cancellationToken)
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

        Error? inputError = PersonFields.Validate(input);
        if (inputError is not null)
        {
            return Result<PersonDetailOutput>.Failure(inputError);
        }

        PersonFields.CopyTo(input, person, protector);

        bool isDocumentTaken = await PersonQueries.IsDocumentTakenAsync(people, actorId, person, cancellationToken);
        if (isDocumentTaken)
        {
            return Result<PersonDetailOutput>.Failure(PersonErrors.DocumentTaken());
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        PersonDetailOutput output = (await detailReader.ReadAsync(actorId, personId, cancellationToken))!;

        return Result<PersonDetailOutput>.Success(output);
    }
}
