using System.Globalization;
using System.Text;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database.Seeding;

/// <summary>
/// Loads the departments and municipalities of Colombia (DIVIPOLA). Safe to run again: it matches by DANE code,
/// adds what is missing and corrects names.
/// </summary>
internal class DivipolaSeeder
{
    private sealed record DepartmentSeed(string Code, string Name);

    private sealed record MunicipalitySeed(string DaneCode, string Name, string DepartmentCode);

    private sealed record DivipolaSeed(List<DepartmentSeed> Departments, List<MunicipalitySeed> Municipalities);

    public async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        DivipolaSeed seed = await SeedDataReader.ReadAsync<DivipolaSeed>("divipola.json", cancellationToken);

        Dictionary<string, Department> departments = await context.Set<Department>()
            .ToDictionaryAsync(department => department.DaneCode, cancellationToken);

        foreach (DepartmentSeed departmentSeed in seed.Departments)
        {
            bool exists = departments.TryGetValue(departmentSeed.Code, out Department? department);
            if (!exists)
            {
                department = new Department { DaneCode = departmentSeed.Code };
                context.Add(department);
                departments[departmentSeed.Code] = department;
            }

            department!.Name = departmentSeed.Name;
        }

        Dictionary<string, Municipality> municipalities = await context.Set<Municipality>()
            .ToDictionaryAsync(municipality => municipality.DaneCode, cancellationToken);

        foreach (MunicipalitySeed municipalitySeed in seed.Municipalities)
        {
            bool exists = municipalities.TryGetValue(municipalitySeed.DaneCode, out Municipality? municipality);
            if (!exists)
            {
                municipality = new Municipality { DaneCode = municipalitySeed.DaneCode };
                context.Add(municipality);
                municipalities[municipalitySeed.DaneCode] = municipality;
            }

            municipality!.Name = municipalitySeed.Name;
            municipality.NormalizedName = NormalizeName(municipalitySeed.Name);
            municipality.Department = departments[municipalitySeed.DepartmentCode];
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeName(string name)
    {
        string decomposed = name.Normalize(NormalizationForm.FormD);
        char[] letters = decomposed
            .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            .ToArray();
        string normalized = new string(letters).ToUpperInvariant();

        return normalized;
    }
}
