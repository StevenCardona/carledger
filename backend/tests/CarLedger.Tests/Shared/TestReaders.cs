using CarLedger.Application.Dashboard;
using CarLedger.Application.Maintenance;
using CarLedger.Application.Movements;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.Extensions.Options;

namespace CarLedger.Tests.Shared;

/// <summary>
/// The shared readers wired to the in-memory context, as the application registers them.
/// </summary>
public static class TestReaders
{
    public static MaintenancePlanReader CreatePlanReader(TestDbContext context)
    {
        MaintenancePlanReader reader = new(
            new Repository<MaintenanceType>(context),
            new Repository<MaintenancePlanItem>(context),
            new Repository<MaintenanceRecord>(context),
            new Repository<OdometerReading>(context),
            new Repository<User>(context),
            TestRules.Vehicle,
            TestRules.Maintenance,
            Options.Create(new UpcomingSettings()));

        return reader;
    }

    public static FixedQuotaReader CreateQuotaReader(TestDbContext context)
    {
        FixedQuotaReader reader = new(new Repository<FixedQuota>(context), new Repository<FixedQuotaEntry>(context));

        return reader;
    }

    public static VehicleMoneyReader CreateMoneyReader(TestDbContext context)
    {
        VehicleMoneyReader reader = new(
            new Repository<FuelLog>(context),
            new Repository<Expense>(context),
            new Repository<MaintenanceRecord>(context),
            new Repository<Income>(context),
            new Repository<ExpenseConcept>(context));

        return reader;
    }

    public static UpcomingReader CreateUpcomingReader(TestDbContext context)
    {
        UpcomingReader reader = new(
            new Repository<Vehicle>(context),
            new Repository<Person>(context),
            new Repository<User>(context),
            TestRules.CreateObligationsReader(context),
            CreatePlanReader(context),
            CreateQuotaReader(context));

        return reader;
    }

    public static VehicleFiguresReader CreateFiguresReader(TestDbContext context)
    {
        VehicleFiguresReader reader = new(
            CreateQuotaReader(context),
            CreateMoneyReader(context),
            new FuelEfficiencyReader(new Repository<FuelLog>(context)),
            CreateUpcomingReader(context));

        return reader;
    }
}
