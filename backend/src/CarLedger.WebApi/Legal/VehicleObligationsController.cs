using CarLedger.Application.Legal;
using CarLedger.Application.Legal.UseCases.ListObligations;
using CarLedger.Application.Legal.UseCases.RecordObligationPayment;
using CarLedger.Application.Shared.Results;
using CarLedger.Models.Legal;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Legal;

/// <summary>
/// The legal documents of a vehicle ("Documentos") and their payments.
/// </summary>
[Route("api/vehicles/{vehicleId:guid}/obligations")]
public class VehicleObligationsController(
    ListObligationsUseCase listObligations,
    RecordObligationPaymentUseCase recordPayment) : ApiController
{
    /// <summary>
    /// Documents that apply to the vehicle, with status, next due date, estimate and source.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> List(Guid vehicleId, CancellationToken cancellationToken)
    {
        Result<List<ObligationOutput>> result = await listObligations.ExecuteAsync(CurrentUserId, vehicleId, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Records a payment: creates the expense and moves the next due date.
    /// </summary>
    [HttpPost("{type}/payment")]
    public async Task<IActionResult> RecordPayment(
        Guid vehicleId,
        ObligationType type,
        RecordObligationPaymentInput input,
        CancellationToken cancellationToken)
    {
        Result<ObligationOutput> result = await recordPayment.ExecuteAsync(CurrentUserId, vehicleId, type, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }
}
