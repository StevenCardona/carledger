using CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;
using CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Admin;

/// <summary>Reference rule load/approve with X-Api-Key (F1-01). No JWT admin role.</summary>
[ApiController]
[AllowAnonymous]
[ReferenceApiKey]
[Route("api/v1/admin/reference/rules")]
public sealed class AdminReferenceRulesController(
    ICreateReferenceRuleUseCase createRule,
    IApproveReferenceRuleUseCase approveRule) : ControllerBase
{
    /// <summary>Creates a draft regulatory rule.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateReferenceRuleInput input,
        CancellationToken cancellationToken)
    {
        var result = await createRule.ExecuteAsync(input, cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        var response = ApiResponse.From(result.Data, Array.Empty<Message>(), StatusCodes.Status201Created);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
    }

    /// <summary>Approves a draft rule, closes the previous open version, invalidates rules cache.</summary>
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await approveRule.ExecuteAsync(
            new ApproveReferenceRuleInput { RuleId = id },
            cancellationToken);
        return ResultHttpMapper.ToActionResult(result);
    }
}
