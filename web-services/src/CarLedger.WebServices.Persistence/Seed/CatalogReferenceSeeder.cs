using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CarLedger.WebServices.Persistence.Seed;

/// <summary>
/// Idempotent Development seed for DIVIPOLA (all departments and municipalities)
/// and the four legal vehicle service types.
/// </summary>
public sealed class CatalogReferenceSeeder(CoreDbContext db, ILogger<CatalogReferenceSeeder> logger)
{
    private const int CityBatchSize = 150;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Ensures DIVIPOLA geography and service types exist. Safe to run on every Development startup.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await EnsureServiceTypesAsync(cancellationToken);
        await EnsureDivipolaAsync(cancellationToken);
    }

    private async Task EnsureServiceTypesAsync(CancellationToken cancellationToken)
    {
        var existing = await db.VehicleServiceTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(item => new { item.Id, item.Code, item.Name })
            .ToListAsync(cancellationToken);
        var byCode = existing.ToDictionary(item => item.Code, StringComparer.OrdinalIgnoreCase);
        var utcNow = DateTimeOffset.UtcNow;
        var added = false;

        void Ensure(Guid preferredId, string code, string name)
        {
            if (byCode.ContainsKey(code))
            {
                return;
            }

            db.VehicleServiceTypes.Add(new VehicleServiceType
            {
                Id = preferredId,
                Code = code,
                Name = name,
                CreatedAt = utcNow,
                UpdatedAt = utcNow
            });
            byCode[code] = new { Id = preferredId, Code = code, Name = name };
            added = true;
        }

        Ensure(DemoSeedIds.ServiceParticular, "particular", "Particular");
        Ensure(DemoSeedIds.ServicePublic, "public", "Público");
        Ensure(DemoSeedIds.ServiceOfficial, "official", "Oficial");
        Ensure(DemoSeedIds.ServiceDiplomatic, "diplomatic", "Diplomático");

        if (added)
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Catalog service types ensured.");
        }
    }

    private async Task EnsureDivipolaAsync(CancellationToken cancellationToken)
    {
        var document = LoadDivipolaDocument();
        logger.LogInformation(
            "Ensuring DIVIPOLA seed ({DepartmentCount} departments, {CityCount} cities) from {Source}.",
            document.Departments.Count,
            document.Cities.Count,
            document.Source);

        var utcNow = DateTimeOffset.UtcNow;

        var departments = await db.Departments
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);
        var departmentsByCode = departments.ToDictionary(
            item => item.Code,
            StringComparer.Ordinal);

        var departmentsAdded = 0;
        foreach (var row in document.Departments)
        {
            var code = row.Code.PadLeft(2, '0');
            if (departmentsByCode.TryGetValue(code, out var existing))
            {
                if (!string.Equals(existing.Name, row.Name, StringComparison.Ordinal))
                {
                    existing.Name = row.Name;
                    existing.UpdatedAt = utcNow;
                }

                continue;
            }

            var id = code switch
            {
                "11" => DemoSeedIds.DepartmentBogotaDc,
                "25" => DemoSeedIds.DepartmentCundinamarca,
                _ => CreateDeterministicGuid("divipola:department", code)
            };

            if (departments.Any(d => d.Id == id))
            {
                id = CreateDeterministicGuid("divipola:department", code);
            }

            var entity = new Department
            {
                Id = id,
                Code = code,
                Name = row.Name,
                CreatedAt = utcNow,
                UpdatedAt = utcNow
            };
            db.Departments.Add(entity);
            departments.Add(entity);
            departmentsByCode[code] = entity;
            departmentsAdded++;
        }

        if (departmentsAdded > 0 || db.ChangeTracker.HasChanges())
        {
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("DIVIPOLA departments ensured ({Added} new).", departmentsAdded);
        }

        if (departmentsByCode.TryGetValue("11", out var bogotaDc))
        {
            var bogotaCity = await db.Cities
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(city => city.DaneCode == "11001", cancellationToken);
            if (bogotaCity is not null
                && (bogotaCity.DepartmentId != bogotaDc.Id
                    || !string.Equals(bogotaCity.Name, "Bogotá, D.C.", StringComparison.Ordinal)))
            {
                bogotaCity.DepartmentId = bogotaDc.Id;
                bogotaCity.Name = "Bogotá, D.C.";
                bogotaCity.UpdatedAt = utcNow;
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation(
                    "Moved Bogotá (11001) to department {DepartmentCode} ({DepartmentId}).",
                    bogotaDc.Code,
                    bogotaDc.Id);
            }
        }

        var existingCities = await db.Cities
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Select(city => new { city.Id, city.DaneCode, city.Name, city.DepartmentId })
            .ToListAsync(cancellationToken);
        var citiesByDane = existingCities.ToDictionary(
            item => item.DaneCode,
            StringComparer.Ordinal);
        var usedIds = existingCities.Select(item => item.Id).ToHashSet();

        var inserted = 0;
        var updated = 0;
        var pendingInBatch = 0;

        foreach (var row in document.Cities)
        {
            var daneCode = row.DaneCode.PadLeft(5, '0');
            var departmentCode = row.DepartmentCode.PadLeft(2, '0');
            if (!departmentsByCode.TryGetValue(departmentCode, out var department))
            {
                logger.LogWarning(
                    "Skipping city {DaneCode}: department {DepartmentCode} missing.",
                    daneCode,
                    departmentCode);
                continue;
            }

            if (citiesByDane.TryGetValue(daneCode, out var existingCity))
            {
                if (string.Equals(existingCity.Name, row.Name, StringComparison.Ordinal)
                    && existingCity.DepartmentId == department.Id)
                {
                    continue;
                }

                var tracked = await db.Cities
                    .IgnoreQueryFilters()
                    .FirstAsync(city => city.Id == existingCity.Id, cancellationToken);
                tracked.Name = row.Name;
                tracked.DepartmentId = department.Id;
                tracked.UpdatedAt = utcNow;
                citiesByDane[daneCode] = new
                {
                    tracked.Id,
                    tracked.DaneCode,
                    tracked.Name,
                    tracked.DepartmentId
                };
                updated++;
                pendingInBatch++;
            }
            else
            {
                var cityId = daneCode == "11001"
                    ? DemoSeedIds.CityBogota
                    : CreateDeterministicGuid("divipola:city", daneCode);

                if (usedIds.Contains(cityId))
                {
                    cityId = CreateDeterministicGuid("divipola:city", daneCode + ":alt");
                }

                var city = new City
                {
                    Id = cityId,
                    DaneCode = daneCode,
                    Name = row.Name,
                    DepartmentId = department.Id,
                    CreatedAt = utcNow,
                    UpdatedAt = utcNow
                };
                db.Cities.Add(city);
                usedIds.Add(cityId);
                citiesByDane[daneCode] = new
                {
                    city.Id,
                    city.DaneCode,
                    city.Name,
                    city.DepartmentId
                };
                inserted++;
                pendingInBatch++;
            }

            if (pendingInBatch >= CityBatchSize)
            {
                await db.SaveChangesAsync(cancellationToken);
                db.ChangeTracker.Clear();
                pendingInBatch = 0;
                logger.LogInformation(
                    "DIVIPOLA city batch saved (inserted so far: {Inserted}, updated: {Updated}).",
                    inserted,
                    updated);
            }
        }

        if (pendingInBatch > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
            db.ChangeTracker.Clear();
        }

        logger.LogInformation(
            "DIVIPOLA ensure finished: {Inserted} cities inserted, {Updated} cities updated.",
            inserted,
            updated);
    }

    private static DivipolaSeedDocument LoadDivipolaDocument()
    {
        var assembly = typeof(CatalogReferenceSeeder).Assembly;
        const string resourceName = "CarLedger.WebServices.Persistence.Seed.Data.divipola.json";
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                $"Embedded resource '{resourceName}' was not found.");

        var document = JsonSerializer.Deserialize<DivipolaSeedDocument>(stream, JsonOptions)
            ?? throw new InvalidOperationException("DIVIPOLA seed JSON could not be deserialized.");

        if (document.Departments.Count == 0 || document.Cities.Count == 0)
        {
            throw new InvalidOperationException("DIVIPOLA seed JSON has no departments or cities.");
        }

        return document;
    }

    /// <summary>
    /// Builds a stable Guid from a scope + key (SHA-1 truncated), so re-runs do not invent new ids.
    /// </summary>
    internal static Guid CreateDeterministicGuid(string scope, string key)
    {
        var bytes = Encoding.UTF8.GetBytes($"{scope}:{key}");
        var hash = SHA1.HashData(bytes);
        var guidBytes = new byte[16];
        Array.Copy(hash, guidBytes, 16);
        guidBytes[7] = (byte)((guidBytes[7] & 0x0F) | 0x50);
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80);
        return new Guid(guidBytes);
    }
}
