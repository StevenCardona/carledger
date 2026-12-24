using CarLedger.Application.People;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Who a movement belongs to (KB §9): the person given, or, when a new movement names nobody, the vehicle's
/// current main driver. A person of another account is a 404.
/// </summary>
public static class MovementPeople
{
    public static async Task<Result<MovementPerson?>> ResolveAsync(
        IReadOnlyRepository<Person> people,
        IReadOnlyRepository<DriverAssignment> assignments,
        Guid actorId,
        Guid vehicleId,
        Guid? personId,
        bool useMainDriverWhenEmpty,
        CancellationToken cancellationToken)
    {
        if (personId is not null)
        {
            MovementPerson? person = await people.Query()
                .Where(candidate => candidate.Id == personId && candidate.UserId == actorId)
                .Select(candidate => new MovementPerson(candidate.Id, candidate.FullName))
                .FirstOrDefaultAsync(cancellationToken);
            if (person is null)
            {
                return Result<MovementPerson?>.Failure(PersonErrors.NotFound());
            }

            return Result<MovementPerson?>.Success(person);
        }

        if (!useMainDriverWhenEmpty)
        {
            return Result<MovementPerson?>.Success(null);
        }

        MovementPerson? mainDriver = await assignments.Query()
            .Where(assignment => assignment.VehicleId == vehicleId
                && assignment.ValidTo == null
                && assignment.Role == AssignmentRole.MainDriver)
            .OrderBy(assignment => assignment.ValidFrom)
            .Select(assignment => new MovementPerson(assignment.PersonId, assignment.Person!.FullName))
            .FirstOrDefaultAsync(cancellationToken);

        return Result<MovementPerson?>.Success(mainDriver);
    }
}
