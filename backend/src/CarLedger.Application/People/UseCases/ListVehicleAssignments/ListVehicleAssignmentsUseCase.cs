using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People.UseCases.ListVehicleAssignments;

/// <summary>
/// Who drives or helps in a vehicle now (with warnings) and who did before.
/// </summary>
public class ListVehicleAssignmentsUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<DriverAssignment> assignments,
    VehicleRules vehicleRules)
{
    public async Task<Result<VehicleAssignmentsOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.Query()
            .Where(candidate => candidate.Id == vehicleId && candidate.UserId == actorId)
            .FirstOrDefaultAsync(cancellationToken);
        if (vehicle is null)
        {
            return Result<VehicleAssignmentsOutput>.Failure(VehicleErrors.NotFound());
        }

        List<DriverAssignment> all = await assignments.Query()
            .Include(assignment => assignment.Person)
            .Where(assignment => assignment.VehicleId == vehicleId)
            .OrderByDescending(assignment => assignment.ValidFrom)
            .ThenByDescending(assignment => assignment.CreatedAt)
            .ToListAsync(cancellationToken);

        List<AssignmentOutput> current = [];
        foreach (DriverAssignment assignment in all.Where(assignment => assignment.ValidTo is null))
        {
            bool drivesAnotherVehicle = await AssignmentQueries.DrivesAnotherVehicleAsync(assignments, assignment.PersonId, vehicleId, cancellationToken);
            List<AssignmentWarning> warnings = BuildAssignmentWarnings.Build(assignment.Person!, vehicle, assignment.Role, drivesAnotherVehicle, vehicleRules);
            current.Add(ToOutput(assignment, vehicle, warnings));
        }

        List<AssignmentOutput> history = all
            .Where(assignment => assignment.ValidTo is not null)
            .Select(assignment => ToOutput(assignment, vehicle, []))
            .ToList();

        VehicleAssignmentsOutput output = new(current, history);

        return Result<VehicleAssignmentsOutput>.Success(output);
    }

    private static AssignmentOutput ToOutput(DriverAssignment assignment, Vehicle vehicle, List<AssignmentWarning> warnings)
    {
        AssignmentOutput output = new(
            assignment.Id,
            vehicle.Id,
            vehicle.Plate,
            assignment.PersonId,
            assignment.Person!.FullName,
            assignment.Role,
            assignment.ValidFrom,
            assignment.ValidTo,
            warnings);

        return output;
    }
}
