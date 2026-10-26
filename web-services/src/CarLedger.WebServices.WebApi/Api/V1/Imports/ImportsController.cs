using CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;
using CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using CarLedger.WebServices.WebApi.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Imports;

/// <summary>Historic CSV import preview + confirm (design B-11).</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class ImportsController(
    ICreateHistoricImportUseCase createImport,
    IConfirmHistoricImportUseCase confirmImport,
    IClerkIdentityResolver identityResolver) : ClerkApiController(identityResolver)
{
    [HttpPost("vehicles/{vehicleId:guid}/imports")]
    [RequestSizeLimit(CreateHistoricImportInput.MaxFileBytes)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid vehicleId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        if (file is null || file.Length == 0)
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("FILE_REQUIRED", "Adjunta un archivo CSV.")));
        }

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, cancellationToken);

        var result = await createImport.ExecuteAsync(
            new CreateHistoricImportInput
            {
                ClerkUserId = identity.ClerkUserId,
                VehicleId = vehicleId,
                FileName = file.FileName,
                Content = memory.ToArray()
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return CreatedResult(result.Data!.Import);
    }

    [HttpPost("imports/{id:guid}/confirm")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        if (!TryResolveIdentity(out var identity))
        {
            return UnauthorizedResult();
        }

        var result = await confirmImport.ExecuteAsync(
            new ConfirmHistoricImportInput
            {
                ClerkUserId = identity.ClerkUserId,
                ImportId = id
            },
            cancellationToken);
        if (!result.IsSuccess)
        {
            return ResultHttpMapper.ToActionResult(result);
        }

        return ResultHttpMapper.ToActionResult(
            Result<object>.Success(new
            {
                import = result.Data!.Import,
                createdCount = result.Data.CreatedCount
            }));
    }
}
