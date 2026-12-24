using CarLedger.Models.People;

namespace CarLedger.Application.People.UseCases.ListPeople;

/// <summary>
/// Query searches the name; Status null lists everyone.
/// </summary>
public record ListPeopleInput(string? Query, PersonStatus? Status, int Page = 1, int PageSize = 20);
