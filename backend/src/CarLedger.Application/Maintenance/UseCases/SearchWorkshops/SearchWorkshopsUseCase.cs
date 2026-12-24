using CarLedger.Application.Shared.Text;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance.UseCases.SearchWorkshops;

/// <summary>
/// The account's workshops whose name contains the typed text (accents and capitals ignored), for the autocomplete.
/// </summary>
public class SearchWorkshopsUseCase(IReadOnlyRepository<Workshop> workshops)
{
    public const int MaxResults = 10;

    public async Task<IReadOnlyList<WorkshopOutput>> ExecuteAsync(Guid actorId, string? query, CancellationToken cancellationToken)
    {
        string normalizedQuery = TextNormalizer.Normalize(query);
        IQueryable<Workshop> own = workshops.Query().Where(workshop => workshop.UserId == actorId);
        if (normalizedQuery.Length > 0)
        {
            own = own.Where(workshop => workshop.NormalizedName.Contains(normalizedQuery));
        }

        List<WorkshopOutput> output = await own
            .OrderBy(workshop => workshop.NormalizedName)
            .Take(MaxResults)
            .Select(workshop => new WorkshopOutput(workshop.Id, workshop.Name, workshop.City))
            .ToListAsync(cancellationToken);

        return output;
    }
}
