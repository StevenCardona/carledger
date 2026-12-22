using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles;

public static class AssignmentLookup
{
    /// <summary>
    /// The people currently assigned to each of the given vehicles, main driver first.
    /// </summary>
    public static async Task<Dictionary<Guid, List<VehicleAssignedPersonOutput>>> CurrentByVehicleAsync(
        IReadOnlyRepository<DriverAssignment> assignments,
        IReadOnlyCollection<Guid> vehicleIds,
        CancellationToken cancellationToken)
    {
        List<DriverAssignment> current = await assignments.Query()
            .Include(assignment => assignment.Person)
            .Where(assignment => vehicleIds.Contains(assignment.VehicleId) && assignment.ValidTo == null)
            .ToListAsync(cancellationToken);

        // Sorted in memory: the role is stored as text, so the database would sort it alphabetically.
        Dictionary<Guid, List<VehicleAssignedPersonOutput>> byVehicle = current
            .OrderBy(assignment => assignment.Role)
            .ThenBy(assignment => assignment.ValidFrom)
            .GroupBy(assignment => assignment.VehicleId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(assignment => new VehicleAssignedPersonOutput(assignment.PersonId, assignment.Person!.FullName, assignment.Role))
                    .ToList());

        return byVehicle;
    }
}
