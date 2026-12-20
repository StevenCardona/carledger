using CarLedger.Database.Seeding;
using CarLedger.Models.Catalog;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Database;

public class DatabaseSeederTests
{
    [Fact]
    public async Task SeedAsync_LoadsEveryCatalog()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(SeedAsync_LoadsEveryCatalog));
        DatabaseSeeder seeder = new(context);

        await seeder.SeedAsync(CancellationToken.None);

        Assert.Equal(33, await context.Set<Department>().CountAsync());
        Assert.Equal(1122, await context.Set<Municipality>().CountAsync());
        Assert.True(await context.Set<VehicleMake>().CountAsync() >= 60);
        Assert.True(await context.Set<VehicleModel>().CountAsync() >= 400);
        Assert.Equal(8, await context.Set<ExpenseCategory>().CountAsync());
        Assert.Equal(20, await context.Set<MaintenanceType>().CountAsync());
    }

    [Fact]
    public async Task SeedAsync_RunTwice_AddsNothing()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(SeedAsync_RunTwice_AddsNothing));
        DatabaseSeeder seeder = new(context);

        await seeder.SeedAsync(CancellationToken.None);
        int municipalities = await context.Set<Municipality>().CountAsync();
        int models = await context.Set<VehicleModel>().CountAsync();
        int concepts = await context.Set<ExpenseConcept>().CountAsync();
        int types = await context.Set<MaintenanceType>().CountAsync();

        await seeder.SeedAsync(CancellationToken.None);

        Assert.Equal(municipalities, await context.Set<Municipality>().CountAsync());
        Assert.Equal(models, await context.Set<VehicleModel>().CountAsync());
        Assert.Equal(concepts, await context.Set<ExpenseConcept>().CountAsync());
        Assert.Equal(types, await context.Set<MaintenanceType>().CountAsync());
    }

    [Fact]
    public async Task SeedAsync_FuelAndMaintenanceConcepts_CannotBePickedByTheUser()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(SeedAsync_FuelAndMaintenanceConcepts_CannotBePickedByTheUser));
        await new DatabaseSeeder(context).SeedAsync(CancellationToken.None);

        List<string> hiddenCodes = await context.Set<ExpenseConcept>()
            .Where(concept => !concept.IsUserSelectable)
            .Select(concept => concept.Code)
            .ToListAsync();

        Assert.Equal(["fuel", "maintenance"], hiddenCodes.Order());
    }
}
