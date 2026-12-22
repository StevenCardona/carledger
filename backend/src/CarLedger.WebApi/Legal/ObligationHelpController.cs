using CarLedger.Application.Legal.UseCases.ListObligationHelp;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Legal;

/// <summary>
/// Plain-Spanish help about every legal document, for the help page.
/// </summary>
[Route("api/help/obligations")]
public class ObligationHelpController(ListObligationHelpUseCase listHelp) : ApiController
{
    /// <summary>
    /// Every document with what it is, who pays it and its source.
    /// </summary>
    [HttpGet]
    public IActionResult List()
    {
        List<ObligationHelpOutput> outputs = listHelp.Execute();

        return Ok(outputs);
    }
}
