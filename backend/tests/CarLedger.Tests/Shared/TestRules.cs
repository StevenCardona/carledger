using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;

namespace CarLedger.Tests.Shared;

/// <summary>
/// The real rule files of the API, copied next to the tests, and the services built on them.
/// </summary>
public static class TestRules
{
    public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "rules");

    public static readonly VehicleRules Vehicle = VehicleRulesLoader.Load(Path.Combine(Folder, "vehicle-types.json"));

    public static readonly LegalRules Legal = LegalRulesLoader.Load(Folder);

    public static readonly MaintenanceRules Maintenance = MaintenanceRulesLoader.Load(Path.Combine(Folder, "maintenance.json"));

    public static readonly MovementWarningRules MovementWarnings = MovementWarningRulesLoader.Load(Path.Combine(Folder, "movement-warnings.json"));

    public static VehicleObligationsReader CreateObligationsReader(TestDbContext context)
    {
        VehicleObligationsReader reader = new(
            new Repository<Vehicle>(context),
            new Repository<VehicleModality>(context),
            new Repository<Obligation>(context),
            Legal,
            Vehicle);

        return reader;
    }
}
