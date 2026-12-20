using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Catalog.UseCases.SearchMakeModels;

/// <summary>
/// Lines of a make whose name contains the text, optionally of one group (moto, liviano, pasajeros, carga); at most 50.
/// </summary>
public class SearchMakeModelsUseCase(IReadOnlyRepository<VehicleMake> makes, IReadOnlyRepository<VehicleModel> models)
{
    private const int MaxResults = 50;

    public async Task<Result<IReadOnlyList<ModelOutput>>> ExecuteAsync(
        Guid makeId,
        string? query,
        VehicleGroup? group,
        CancellationToken cancellationToken)
    {
        bool makeExists = await makes.AnyAsync(make => make.Id == makeId, cancellationToken);
        if (!makeExists)
        {
            return Result<IReadOnlyList<ModelOutput>>.Failure(Error.NotFound("catalog.make_not_found", "No encontramos esa marca."));
        }

        string text = query?.Trim().ToLowerInvariant() ?? string.Empty;

        IQueryable<VehicleModel> matchingModels = models.Query()
            .Where(model => model.MakeId == makeId && model.Name.ToLower().Contains(text));
        if (group is not null)
        {
            matchingModels = matchingModels.Where(model => model.Group == group);
        }

        List<ModelOutput> results = await matchingModels
            .OrderBy(model => model.Name)
            .Take(MaxResults)
            .Select(model => new ModelOutput(model.Id, model.Name, model.Group))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<ModelOutput>>.Success(results);
    }
}
