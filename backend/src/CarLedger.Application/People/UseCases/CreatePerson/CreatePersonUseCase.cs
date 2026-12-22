using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Database.Shared.Security;
using CarLedger.Models.People;

namespace CarLedger.Application.People.UseCases.CreatePerson;

/// <summary>
/// Registers a driver or helper (KB §9). The document number is unique per account (checked on its blind index).
/// </summary>
public class CreatePersonUseCase(
    IRepository<Person> people,
    IUnitOfWork unitOfWork,
    DataProtector protector,
    PersonDetailReader detailReader)
{
    public async Task<Result<PersonDetailOutput>> ExecuteAsync(Guid actorId, PersonInput input, CancellationToken cancellationToken)
    {
        Error? inputError = PersonFields.Validate(input);
        if (inputError is not null)
        {
            return Result<PersonDetailOutput>.Failure(inputError);
        }

        Person person = new() { UserId = actorId };
        PersonFields.CopyTo(input, person, protector);

        bool isDocumentTaken = await PersonQueries.IsDocumentTakenAsync(people, actorId, person, cancellationToken);
        if (isDocumentTaken)
        {
            return Result<PersonDetailOutput>.Failure(PersonErrors.DocumentTaken());
        }

        people.Add(person);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        PersonDetailOutput output = (await detailReader.ReadAsync(actorId, person.Id, cancellationToken))!;

        return Result<PersonDetailOutput>.Success(output);
    }
}
