using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.People.UseCases.AssignPerson;

/// <summary>
/// Assigns a person to a vehicle with a role (KB §9). A vehicle can have several current assignments; the answer
/// carries warnings (licence category, driver of another vehicle) that never block.
/// </summary>
public class AssignPersonUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<Person> people,
    IRepository<DriverAssignment> assignments,
    IUnitOfWork unitOfWork,
    VehicleRules vehicleRules)
{
    public async Task<Result<AssignmentOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, AssignPersonInput input, CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.GetByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null || vehicle.UserId != actorId)
        {
            return Result<AssignmentOutput>.Failure(VehicleErrors.NotFound());
        }

        Person? person = input.PersonId is null ? null : await people.GetByIdAsync(input.PersonId.Value, cancellationToken);
        if (person is null || person.UserId != actorId)
        {
            return Result<AssignmentOutput>.Failure(PersonErrors.NotFound());
        }

        if (person.Status == PersonStatus.Inactive)
        {
            return Result<AssignmentOutput>.Failure(PersonErrors.Inactive());
        }

        if (input.Role is null)
        {
            return Result<AssignmentOutput>.Failure(Error.Validation("assignment.role_required", "Elige el rol en el vehículo.", new { field = "role" }));
        }

        DateOnly today = BogotaClock.Today();
        DateOnly validFrom = input.ValidFrom ?? today;
        if (validFrom > today)
        {
            return Result<AssignmentOutput>.Failure(Error.Validation(
                "assignment.invalid_date", "La fecha no puede ser futura.", new { field = "validFrom" }));
        }

        bool isAlreadyAssigned = await assignments.AnyAsync(
            assignment => assignment.VehicleId == vehicleId && assignment.PersonId == person.Id && assignment.ValidTo == null,
            cancellationToken);
        if (isAlreadyAssigned)
        {
            return Result<AssignmentOutput>.Failure(Error.Conflict("assignment.already_assigned", "Esa persona ya está asignada a este vehículo."));
        }

        bool drivesAnotherVehicle = await AssignmentQueries.DrivesAnotherVehicleAsync(assignments, person.Id, vehicleId, cancellationToken);

        DriverAssignment assignment = new()
        {
            VehicleId = vehicleId,
            PersonId = person.Id,
            Role = input.Role.Value,
            ValidFrom = validFrom
        };
        assignments.Add(assignment);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<AssignmentWarning> warnings = BuildAssignmentWarnings.Build(person, vehicle, assignment.Role, drivesAnotherVehicle, vehicleRules);
        AssignmentOutput output = new(
            assignment.Id,
            vehicleId,
            vehicle.Plate,
            person.Id,
            person.FullName,
            assignment.Role,
            assignment.ValidFrom,
            assignment.ValidTo,
            warnings);

        return Result<AssignmentOutput>.Success(output);
    }
}
