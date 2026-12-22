using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.People.UseCases.EndAssignment;

/// <summary>
/// Removes a person from a vehicle: the assignment gets its end date and stays in the history (KB §9).
/// Moving someone is ending one assignment and starting another.
/// </summary>
public class EndAssignmentUseCase(
    IRepository<DriverAssignment> assignments,
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<Person> people,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<AssignmentOutput>> ExecuteAsync(Guid actorId, Guid assignmentId, EndAssignmentInput input, CancellationToken cancellationToken)
    {
        DriverAssignment? assignment = await assignments.GetByIdAsync(assignmentId, cancellationToken);
        Vehicle? vehicle = assignment is null ? null : await vehicles.GetByIdAsync(assignment.VehicleId, cancellationToken);
        if (assignment is null || vehicle is null || vehicle.UserId != actorId)
        {
            return Result<AssignmentOutput>.Failure(PersonErrors.AssignmentNotFound());
        }

        if (assignment.ValidTo is not null)
        {
            return Result<AssignmentOutput>.Failure(Error.Conflict("assignment.already_ended", "Esa asignación ya terminó."));
        }

        DateOnly today = BogotaClock.Today();
        DateOnly validTo = input.ValidTo ?? today;
        bool isInvalidDate = validTo > today || validTo < assignment.ValidFrom;
        if (isInvalidDate)
        {
            return Result<AssignmentOutput>.Failure(Error.Validation(
                "assignment.invalid_date", "La fecha debe estar entre el inicio de la asignación y hoy.", new { field = "validTo" }));
        }

        assignment.ValidTo = validTo;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        Person person = (await people.GetByIdAsync(assignment.PersonId, cancellationToken))!;
        AssignmentOutput output = new(
            assignment.Id,
            vehicle.Id,
            vehicle.Plate,
            person.Id,
            person.FullName,
            assignment.Role,
            assignment.ValidFrom,
            assignment.ValidTo,
            []);

        return Result<AssignmentOutput>.Success(output);
    }
}
