using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListCities;

public sealed class ListCitiesUseCase(
    IReadOnlyRepository<City> cityReadRepository,
    IReadOnlyRepository<Department> departmentReadRepository,
    ICachePort cache,
    IValidator<ListCitiesInput> validator) : IListCitiesUseCase
{
    public async Task<Result<ListCitiesOutput>> ExecuteAsync(
        ListCitiesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListCitiesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var query = string.IsNullOrWhiteSpace(input.Q) ? null : input.Q.Trim();
        var cacheKey = CacheKeys.Catalog("cities");
        if (query is null)
        {
            var cached = await cache.GetAsync<ListCitiesOutput>(cacheKey, cancellationToken);
            if (cached is not null)
            {
                return Result<ListCitiesOutput>.Success(cached);
            }
        }

        var cities = await cityReadRepository.ListAsync(cancellationToken: cancellationToken);
        var departments = await departmentReadRepository.ListAsync(cancellationToken: cancellationToken);
        var departmentNames = departments.ToDictionary(d => d.Id, d => d.Name);

        IEnumerable<City> filtered = cities;
        if (query is not null)
        {
            filtered = cities.Where(city =>
                city.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || city.DaneCode.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        var output = new ListCitiesOutput
        {
            Items = filtered
                .OrderBy(city => city.Name, StringComparer.OrdinalIgnoreCase)
                .Select(city => new CatalogCityItem
                {
                    Id = city.Id,
                    DaneCode = city.DaneCode,
                    Name = city.Name,
                    DepartmentId = city.DepartmentId,
                    DepartmentName = departmentNames.GetValueOrDefault(city.DepartmentId, string.Empty)
                })
                .ToArray()
        };

        if (query is null)
        {
            await cache.SetAsync(cacheKey, output, CacheKeys.CatalogTtl, cancellationToken);
        }

        return Result<ListCitiesOutput>.Success(output);
    }
}
