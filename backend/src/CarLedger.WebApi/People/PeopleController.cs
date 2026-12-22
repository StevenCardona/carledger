using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.ActivatePerson;
using CarLedger.Application.People.UseCases.CreatePerson;
using CarLedger.Application.People.UseCases.GetPerson;
using CarLedger.Application.People.UseCases.InactivatePerson;
using CarLedger.Application.People.UseCases.ListPeople;
using CarLedger.Application.People.UseCases.UpdatePerson;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Models.People;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.People;

/// <summary>
/// Drivers and helpers of the account. Nobody is ever deleted: a person is inactivated and the history stays.
/// </summary>
[Route("api/people")]
public class PeopleController(
    CreatePersonUseCase createPerson,
    UpdatePersonUseCase updatePerson,
    ListPeopleUseCase listPeople,
    GetPersonUseCase getPerson,
    InactivatePersonUseCase inactivatePerson,
    ActivatePersonUseCase activatePerson) : ApiController
{
    /// <summary>
    /// Registers a person.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(PersonInput input, CancellationToken cancellationToken)
    {
        Result<PersonDetailOutput> result = await createPerson.ExecuteAsync(CurrentUserId, input, cancellationToken);
        if (result.Error is not null)
        {
            return FromResult(result);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    /// <summary>
    /// The people of the account, paged, with their current vehicles and licence state.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] string? query,
        [FromQuery] PersonStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        ListPeopleInput input = new(query, status, page, pageSize);
        PagedOutput<PersonListItemOutput> output = await listPeople.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return Ok(output);
    }

    /// <summary>
    /// A person with licence state, assignment history and documents.
    /// </summary>
    [HttpGet("{personId:guid}")]
    public async Task<IActionResult> Get(Guid personId, CancellationToken cancellationToken)
    {
        Result<PersonDetailOutput> result = await getPerson.ExecuteAsync(CurrentUserId, personId, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Replaces every field of a person.
    /// </summary>
    [HttpPut("{personId:guid}")]
    public async Task<IActionResult> Update(Guid personId, PersonInput input, CancellationToken cancellationToken)
    {
        Result<PersonDetailOutput> result = await updatePerson.ExecuteAsync(CurrentUserId, personId, input, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Inactivates a person and ends their current assignments today.
    /// </summary>
    [HttpPost("{personId:guid}/inactivate")]
    public async Task<IActionResult> Inactivate(Guid personId, CancellationToken cancellationToken)
    {
        Result<PersonDetailOutput> result = await inactivatePerson.ExecuteAsync(CurrentUserId, personId, cancellationToken);

        return FromResult(result);
    }

    /// <summary>
    /// Makes an inactive person active again.
    /// </summary>
    [HttpPost("{personId:guid}/activate")]
    public async Task<IActionResult> Activate(Guid personId, CancellationToken cancellationToken)
    {
        Result<PersonDetailOutput> result = await activatePerson.ExecuteAsync(CurrentUserId, personId, cancellationToken);

        return FromResult(result);
    }
}
