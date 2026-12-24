using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.People.UseCases.GetPerson;

/// <summary>
/// A person with licence state, assignment history and documents.
/// </summary>
public class GetPersonUseCase(PersonDetailReader detailReader)
{
    public async Task<Result<PersonDetailOutput>> ExecuteAsync(Guid actorId, Guid personId, CancellationToken cancellationToken)
    {
        PersonDetailOutput? output = await detailReader.ReadAsync(actorId, personId, cancellationToken);
        if (output is null)
        {
            return Result<PersonDetailOutput>.Failure(PersonErrors.NotFound());
        }

        return Result<PersonDetailOutput>.Success(output);
    }
}
