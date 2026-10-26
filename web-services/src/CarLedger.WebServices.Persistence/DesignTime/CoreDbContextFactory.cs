using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CarLedger.WebServices.Persistence.DesignTime;

public sealed class CoreDbContextFactory : IDesignTimeDbContextFactory<CoreDbContext>
{
    public CoreDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        var connectionString =
            configuration.GetConnectionString("CoreDbMigrations")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__CoreDbMigrations")
            ?? configuration.GetConnectionString("CoreDb")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__CoreDb")
            ?? "Host=localhost;Port=5432;Database=carledger;Username=postgres;Password=postgres";

        connectionString = NeonConnectionString.ResolveForWindowsDns(connectionString);

        var optionsBuilder = new DbContextOptionsBuilder<CoreDbContext>();
        optionsBuilder.UseNpgsql(
            connectionString,
            npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CoreDbContext.SchemaName));

        return new CoreDbContext(optionsBuilder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var webApiPath = Path.GetFullPath(
            Path.Combine(Directory.GetCurrentDirectory(), "..", "CarLedger.WebServices.WebApi"));

        if (!Directory.Exists(webApiPath))
        {
            webApiPath = Path.GetFullPath(
                Path.Combine(Directory.GetCurrentDirectory(), "src", "CarLedger.WebServices.WebApi"));
        }

        return new ConfigurationBuilder()
            .SetBasePath(Directory.Exists(webApiPath) ? webApiPath : Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddJsonFile("appsettings.Development.local.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
    }
}
