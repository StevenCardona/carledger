using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;

public sealed class ListMakesUseCase(
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    ICachePort cache,
    IValidator<ListMakesInput> validator) : IListMakesUseCase
{
    public async Task<Result<ListMakesOutput>> ExecuteAsync(
        ListMakesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListMakesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var cacheKey = CacheKeys.Catalog("makes");
        var cached = await cache.GetAsync<ListMakesOutput>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return Result<ListMakesOutput>.Success(cached);
        }

        var makes = await makeReadRepository.ListAsync(cancellationToken: cancellationToken);
        var output = new ListMakesOutput
        {
            Items = makes
                .OrderBy(make => make.Name, StringComparer.OrdinalIgnoreCase)
                .Select(make => new CatalogMakeItem
                {
                    Id = make.Id,
                    Code = make.Code,
                    Name = make.Name
                })
                .ToArray()
        };

        await cache.SetAsync(cacheKey, output, CacheKeys.CatalogTtl, cancellationToken);
        return Result<ListMakesOutput>.Success(output);
    }
}
