using CarLedger.Application.Catalog;
using CarLedger.Application.Catalog.UseCases.GetVehicleTypes;
using CarLedger.Application.Catalog.UseCases.ListExpenseConcepts;
using CarLedger.Application.Catalog.UseCases.ListMaintenanceTypes;
using CarLedger.Application.Catalog.UseCases.SearchMakeModels;
using CarLedger.Application.Catalog.UseCases.SearchMakes;
using CarLedger.Application.Catalog.UseCases.SearchMunicipalities;
using CarLedger.Application.Shared.Results;
using CarLedger.Models.Vehicles;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Catalog;

/// <summary>
/// Read-only lists the vehicle form needs: types and modalities, municipalities, makes and lines.
/// </summary>
[Route("api/catalog")]
public class CatalogController(
    GetVehicleTypesUseCase getVehicleTypes,
    SearchMunicipalitiesUseCase searchMunicipalities,
    SearchMakesUseCase searchMakes,
    SearchMakeModelsUseCase searchMakeModels,
    ListExpenseConceptsUseCase listExpenseConcepts,
    ListMaintenanceTypesUseCase listMaintenanceTypes) : ApiController
{
    [HttpGet("maintenance-types")]
    public async Task<IActionResult> GetMaintenanceTypes(CancellationToken cancellationToken)
    {
        IReadOnlyList<MaintenanceTypeOutput> types = await listMaintenanceTypes.ExecuteAsync(cancellationToken);

        return Ok(types);
    }

    [HttpGet("expense-concepts")]
    public async Task<IActionResult> GetExpenseConcepts(CancellationToken cancellationToken)
    {
        IReadOnlyList<ExpenseCategoryOutput> categories = await listExpenseConcepts.ExecuteAsync(cancellationToken);

        return Ok(categories);
    }

    [HttpGet("vehicle-types")]
    public IActionResult GetVehicleTypes()
    {
        VehicleTypesOutput output = getVehicleTypes.Execute();

        return Ok(output);
    }

    [HttpGet("municipalities")]
    public async Task<IActionResult> GetMunicipalities([FromQuery] string? query, CancellationToken cancellationToken)
    {
        IReadOnlyList<MunicipalityOutput> results = await searchMunicipalities.ExecuteAsync(query, cancellationToken);

        return Ok(results);
    }

    [HttpGet("makes")]
    public async Task<IActionResult> GetMakes([FromQuery] string? query, CancellationToken cancellationToken)
    {
        IReadOnlyList<MakeOutput> results = await searchMakes.ExecuteAsync(query, cancellationToken);

        return Ok(results);
    }

    [HttpGet("makes/{makeId:guid}/models")]
    public async Task<IActionResult> GetMakeModels(
        Guid makeId,
        [FromQuery] string? query,
        [FromQuery] VehicleGroup? group,
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<ModelOutput>> result = await searchMakeModels.ExecuteAsync(makeId, query, group, cancellationToken);

        return FromResult(result);
    }
}
