using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Persistence.Interceptors;
using CarLedger.WebServices.Persistence.Repositories;
using CarLedger.WebServices.Persistence.Seed;
using CarLedger.WebServices.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.WebServices.Persistence;

/// <summary>
/// Registers EF Core, repositories, unit of work, and demo seeding for the Persistence layer.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds <see cref="CoreDbContext"/> (Npgsql), open-generic repositories, and <see cref="Seed.DemoDataSeeder"/>.
    /// Requires <c>ConnectionStrings:CoreDb</c>.
    /// </summary>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CoreDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'CoreDb' is required. Set ConnectionStrings__CoreDb.");
        }

        connectionString = NeonConnectionString.ResolveForWindowsDns(connectionString);

        services.AddSingleton<AuditableEntityInterceptor>();

        services.AddDbContext<CoreDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CoreDbContext.SchemaName));
            options.AddInterceptors(serviceProvider.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped(typeof(IReadOnlyRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddScoped<IDomainUserStore, Identity.DomainUserStore>();
        services.AddScoped<DemoDataSeeder>();
        services.AddScoped<CatalogReferenceSeeder>();
        services.AddScoped<ColombiaVehicleCatalogSeeder>();

        return services;
    }
}
