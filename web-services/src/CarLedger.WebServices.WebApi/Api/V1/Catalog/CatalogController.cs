using CarLedger.WebServices.Application.Catalog.UseCases.ListCities;
using CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;
using CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseConcepts;
using CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;
using CarLedger.WebServices.Application.Catalog.UseCases.ListModels;
using CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;
using CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;
using CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Catalog;

/// <summary>Authenticated read-only catalog endpoints (makes, models, trims, classification, cities).</summary>
[ApiController]
[Authorize]
[Route("api/v1/catalog")]
public sealed class CatalogController(
    IListMakesUseCase listMakes,
    IListModelsUseCase listModels,
    IListTrimsUseCase listTrims,
    IListVehicleClassesUseCase listVehicleClasses,
    IListServiceTypesUseCase listServiceTypes,
    IListCitiesUseCase listCities,
    IListExpenseCategoriesUseCase listExpenseCategories,
    IListExpenseConceptsUseCase listExpenseConcepts) : ControllerBase
{
    /// <summary>Lists vehicle makes.</summary>
    [HttpGet("makes")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMakes(CancellationToken cancellationToken)
    {
        var result = await listMakes.ExecuteAsync(new ListMakesInput(), cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists models for a make.</summary>
    [HttpGet("models")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetModels(
        [FromQuery] Guid? makeId,
        CancellationToken cancellationToken)
    {
        if (makeId is null || makeId == Guid.Empty)
        {
            return InvalidQuery("MAKE_ID_REQUIRED", "makeId is required.");
        }

        var result = await listModels.ExecuteAsync(
            new ListModelsInput { MakeId = makeId.Value },
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists trims for a model.</summary>
    [HttpGet("trims")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetTrims(
        [FromQuery] Guid? modelId,
        CancellationToken cancellationToken)
    {
        if (modelId is null || modelId == Guid.Empty)
        {
            return InvalidQuery("MODEL_ID_REQUIRED", "modelId is required.");
        }

        var result = await listTrims.ExecuteAsync(
            new ListTrimsInput { ModelId = modelId.Value },
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists vehicle classes (physical classification axis).</summary>
    [HttpGet("vehicle-classes")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetVehicleClasses(CancellationToken cancellationToken)
    {
        var result = await listVehicleClasses.ExecuteAsync(
            new ListVehicleClassesInput(),
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists legal service types.</summary>
    [HttpGet("service-types")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetServiceTypes(CancellationToken cancellationToken)
    {
        var result = await listServiceTypes.ExecuteAsync(
            new ListServiceTypesInput(),
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists cities (DIVIPOLA), optionally filtered by name or DANE code.</summary>
    [HttpGet("cities")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCities(
        [FromQuery] string? q,
        CancellationToken cancellationToken)
    {
        var result = await listCities.ExecuteAsync(
            new ListCitiesInput { Q = q },
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists seeded expense categories.</summary>
    [HttpGet("expense-categories")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetExpenseCategories(CancellationToken cancellationToken)
    {
        var result = await listExpenseCategories.ExecuteAsync(
            new ListExpenseCategoriesInput(),
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    /// <summary>Lists the seven expense concepts (code, Spanish label, derived category code).</summary>
    [HttpGet("expense-concepts")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetExpenseConcepts(CancellationToken cancellationToken)
    {
        var result = await listExpenseConcepts.ExecuteAsync(
            new ListExpenseConceptsInput(),
            cancellationToken);
        return ToListResult(result, output => output.Items);
    }

    private static IActionResult ToListResult<TOutput, TItem>(
        Result<TOutput> result,
        Func<TOutput, IReadOnlyList<TItem>> itemsSelector)
    {
        if (!result.IsSuccess || result.Data is null)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<IReadOnlyList<TItem>>.Success(itemsSelector(result.Data)));
    }

    private static IActionResult InvalidQuery(string code, string text) =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.ValidationError,
                new Message(code, text)));
}
