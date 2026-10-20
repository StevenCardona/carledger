using CarLedger.WebServices.Application.Catalog.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListCities;

public sealed class ListCitiesUseCase(
    IReadOnlyRepository<City> cityReadRepository,
    IReadOnlyRepository<Department> departmentReadRepository,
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

        var cities = await cityReadRepository.ListAsync(cancellationToken: cancellationToken);
        var departments = await departmentReadRepository.ListAsync(cancellationToken: cancellationToken);
        var departmentNames = departments.ToDictionary(d => d.Id, d => d.Name);

        var query = string.IsNullOrWhiteSpace(input.Q) ? null : input.Q.Trim();
        IEnumerable<City> filtered = cities;
        if (query is not null)
        {
            filtered = cities.Where(city =>
                city.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
                || city.DaneCode.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        var items = filtered
            .OrderBy(city => city.Name, StringComparer.OrdinalIgnoreCase)
            .Select(city => new CatalogCityItem
            {
                Id = city.Id,
                DaneCode = city.DaneCode,
                Name = city.Name,
                DepartmentId = city.DepartmentId,
                DepartmentName = departmentNames.GetValueOrDefault(city.DepartmentId, string.Empty)
            })
            .ToArray();

        return Result<ListCitiesOutput>.Success(new ListCitiesOutput { Items = items });
    }
}
