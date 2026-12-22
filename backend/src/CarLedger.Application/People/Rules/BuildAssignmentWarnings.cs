using CarLedger.Application.Vehicles.Rules;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// Warnings of a driver assignment (KB §9): the licence category does not fit the vehicle (e.g. B1 in a buseta),
/// or the person is already the current driver of another vehicle. Helpers and "Cliente ocasional" get none.
/// </summary>
public static class BuildAssignmentWarnings
{
    public static List<AssignmentWarning> Build(
        Person person,
        Vehicle vehicle,
        AssignmentRole role,
        bool drivesAnotherVehicle,
        VehicleRules vehicleRules)
    {
        List<AssignmentWarning> warnings = [];
        bool isDriver = role is AssignmentRole.MainDriver or AssignmentRole.RelayDriver;
        if (!isDriver || person.IsGenericClient)
        {
            return warnings;
        }

        List<string> allowed = vehicleRules.FindLicenceCategories(vehicle.Type, vehicle.Service, vehicle.DisplacementCc);
        bool fits = CheckLicenceCategory.Fits(person.LicenceCategories ?? [], allowed);
        if (!fits)
        {
            string needed = string.Join(" o ", allowed);
            warnings.Add(new AssignmentWarning(
                "assignment.licence_category",
                $"Su licencia no tiene la categoría para este vehículo (necesita {needed})."));
        }

        if (drivesAnotherVehicle)
        {
            warnings.Add(new AssignmentWarning(
                "assignment.driver_elsewhere",
                "Esta persona ya es conductora de otro vehículo."));
        }

        return warnings;
    }
}
