using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

public static class AssignmentQueries
{
    /// <summary>
    /// Whether the person is the current driver (main or relay) of a vehicle other than the given one.
    /// </summary>
    public static async Task<bool> DrivesAnotherVehicleAsync(
        IReadOnlyRepository<DriverAssignment> assignments,
        Guid personId,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        bool drivesAnother = await assignments.AnyAsync(
            assignment => assignment.PersonId == personId
                && assignment.VehicleId != vehicleId
                && assignment.ValidTo == null
                && assignment.Role != AssignmentRole.Helper,
            cancellationToken);

        return drivesAnother;
    }
}
