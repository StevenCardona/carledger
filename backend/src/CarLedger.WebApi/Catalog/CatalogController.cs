using CarLedger.Application.Catalog;
using CarLedger.Application.Catalog.UseCases.GetVehicleTypes;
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
    SearchMakeModelsUseCase searchMakeModels) : ApiController
{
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
