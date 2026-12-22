using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People.UseCases.ListPeople;

/// <summary>
/// The people of the account, "Cliente ocasional" first and then by name, with their current vehicles and licence state.
/// </summary>
public class ListPeopleUseCase(
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<DriverAssignment> assignments,
    IReadOnlyRepository<User> users)
{
    private const int MaxPageSize = 50;

    public async Task<PagedOutput<PersonListItemOutput>> ExecuteAsync(Guid actorId, ListPeopleInput input, CancellationToken cancellationToken)
    {
        int page = Math.Max(input.Page, 1);
        int pageSize = Math.Clamp(input.PageSize, 1, MaxPageSize);

        IQueryable<Person> query = people.Query().Where(person => person.UserId == actorId);
        if (input.Status is not null)
        {
            query = query.Where(person => person.Status == input.Status);
        }

        string search = input.Query?.Trim().ToLower() ?? string.Empty;
        if (search.Length > 0)
        {
            query = query.Where(person => person.FullName.ToLower().Contains(search));
        }

        int total = await query.CountAsync(cancellationToken);

        List<Person> pagePeople = await query
            .OrderByDescending(person => person.IsGenericClient)
            .ThenBy(person => person.FullName)
            .ThenBy(person => person.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<Guid> personIds = pagePeople.Select(person => person.Id).ToList();
        List<DriverAssignment> currentAssignments = await assignments.Query()
            .Include(assignment => assignment.Vehicle)
            .Where(assignment => personIds.Contains(assignment.PersonId) && assignment.ValidTo == null)
            .ToListAsync(cancellationToken);

        User user = (await users.GetByIdAsync(actorId, cancellationToken))!;
        DateOnly today = BogotaClock.Today();

        List<PersonListItemOutput> items = [];
        foreach (Person person in pagePeople)
        {
            List<CurrentVehicleOutput> vehicles = currentAssignments
                .Where(assignment => assignment.PersonId == person.Id)
                .Select(assignment => new CurrentVehicleOutput(assignment.VehicleId, assignment.Vehicle!.Plate, assignment.Role))
                .ToList();
            LicenceState licenceState = CalculateLicenceState.Calculate(person.LicenceCategories ?? [], today, user.AlertLeadDays);
            items.Add(new PersonListItemOutput(
                person.Id,
                person.FullName,
                person.Role,
                person.Status,
                person.IsGenericClient,
                vehicles,
                licenceState.Status,
                licenceState.NextExpiry));
        }

        PagedOutput<PersonListItemOutput> output = new(items, page, pageSize, total);

        return output;
    }
}
