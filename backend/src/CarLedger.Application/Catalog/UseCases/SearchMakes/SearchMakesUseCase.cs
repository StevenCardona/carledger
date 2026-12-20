using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Catalog.UseCases.SearchMakes;

/// <summary>
/// Vehicle makes whose name contains the text; at most 20, by name.
/// </summary>
public class SearchMakesUseCase(IReadOnlyRepository<VehicleMake> makes)
{
    private const int MaxResults = 20;

    public async Task<IReadOnlyList<MakeOutput>> ExecuteAsync(string? query, CancellationToken cancellationToken)
    {
        string text = query?.Trim().ToLowerInvariant() ?? string.Empty;

        List<MakeOutput> results = await makes.Query()
            .Where(make => make.Name.ToLower().Contains(text))
            .OrderBy(make => make.Name)
            .Take(MaxResults)
            .Select(make => new MakeOutput(make.Id, make.Name))
            .ToListAsync(cancellationToken);

        return results;
    }
}
