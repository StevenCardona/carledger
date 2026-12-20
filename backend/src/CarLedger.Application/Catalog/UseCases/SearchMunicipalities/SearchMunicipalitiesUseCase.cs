using CarLedger.Application.Shared.Text;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Catalog.UseCases.SearchMunicipalities;

/// <summary>
/// Municipalities whose name contains the text, ignoring accents and capitals; at most 20, by name.
/// </summary>
public class SearchMunicipalitiesUseCase(IReadOnlyRepository<Municipality> municipalities)
{
    private const int MaxResults = 20;

    public async Task<IReadOnlyList<MunicipalityOutput>> ExecuteAsync(string? query, CancellationToken cancellationToken)
    {
        string normalizedQuery = TextNormalizer.Normalize(query);

        List<MunicipalityOutput> results = await municipalities.Query()
            .Where(municipality => municipality.NormalizedName.Contains(normalizedQuery))
            .OrderBy(municipality => municipality.NormalizedName)
            .Take(MaxResults)
            .Select(municipality => new MunicipalityOutput(
                municipality.Id,
                municipality.Name,
                municipality.Department!.Name))
            .ToListAsync(cancellationToken);

        return results;
    }
}
