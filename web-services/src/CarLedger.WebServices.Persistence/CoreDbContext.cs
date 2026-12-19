using System.Reflection;
using CarLedger.WebServices.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.WebServices.Persistence;

/// <summary>
/// EF Core context for the PostgreSQL <c>core</c> schema (domain source of truth).
/// </summary>
public sealed class CoreDbContext : DbContext
{
    /// <summary>Default PostgreSQL schema for all mapped tables.</summary>
    public const string SchemaName = "core";

    public CoreDbContext(DbContextOptions<CoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<City> Cities => Set<City>();

    public DbSet<User> Users => Set<User>();

    public DbSet<VehicleMake> VehicleMakes => Set<VehicleMake>();

    public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();

    public DbSet<VehicleTrim> VehicleTrims => Set<VehicleTrim>();

    public DbSet<VehicleClass> VehicleClasses => Set<VehicleClass>();

    public DbSet<VehicleServiceType> VehicleServiceTypes => Set<VehicleServiceType>();

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();

    public DbSet<VehicleOwnership> VehicleOwnerships => Set<VehicleOwnership>();

    public DbSet<VehicleMember> VehicleMembers => Set<VehicleMember>();

    public DbSet<VehicleActivity> VehicleActivities => Set<VehicleActivity>();

    public DbSet<VehicleFieldChange> VehicleFieldChanges => Set<VehicleFieldChange>();

    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    public DbSet<MaintenanceItem> MaintenanceItems => Set<MaintenanceItem>();

    public DbSet<FuelLog> FuelLogs => Set<FuelLog>();

    public DbSet<Income> Incomes => Set<Income>();

    public DbSet<IncomeSchedule> IncomeSchedules => Set<IncomeSchedule>();

    public DbSet<PendingItem> PendingItems => Set<PendingItem>();

    public DbSet<Provider> Providers => Set<Provider>();

    public DbSet<Fleet> Fleets => Set<Fleet>();

    public DbSet<FleetVehicle> FleetVehicles => Set<FleetVehicle>();

    public DbSet<InsurancePolicy> InsurancePolicies => Set<InsurancePolicy>();

    public DbSet<VehicleEvent> VehicleEvents => Set<VehicleEvent>();

    public DbSet<MaintenancePlan> MaintenancePlans => Set<MaintenancePlan>();

    public DbSet<MaintenancePlanItem> MaintenancePlanItems => Set<MaintenancePlanItem>();

    public DbSet<HistoricImport> HistoricImports => Set<HistoricImport>();

    public DbSet<HistoricImportRow> HistoricImportRows => Set<HistoricImportRow>();

    public DbSet<Attachment> Attachments => Set<Attachment>();

    public DbSet<RegulatoryRule> RegulatoryRules => Set<RegulatoryRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(AuditableEntity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            if (entityType.ClrType.IsAbstract)
            {
                continue;
            }

            typeof(CoreDbContext)
                .GetMethod(nameof(SetSoftDeleteFilter), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(entityType.ClrType)
                .Invoke(null, [modelBuilder]);
        }

        modelBuilder.ApplySnakeCaseNames();
        base.OnModelCreating(modelBuilder);
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : AuditableEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(entity => entity.DeletedAt == null);
    }
}
