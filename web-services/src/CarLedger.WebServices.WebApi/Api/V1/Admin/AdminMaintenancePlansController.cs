using CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Admin;

/// <summary>Reference maintenance plan load with X-Api-Key (design B-09).</summary>
[ApiController]
[AllowAnonymous]
[ReferenceApiKey]
[Route("api/v1/admin/maintenance-plans")]
public sealed class AdminMaintenancePlansController(
    ICreateMaintenancePlanUseCase createPlan) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateMaintenancePlanInput input,
        CancellationToken cancellationToken)
    {
        var result = await createPlan.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        var response = ApiResponse.From(result.Data, Array.Empty<Message>(), StatusCodes.Status201Created);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
    }
}
