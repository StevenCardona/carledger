using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Builds income outputs with the person's name.
/// </summary>
public class IncomeReader(IReadOnlyRepository<Income> incomes)
{
    public async Task<Dictionary<Guid, IncomeOutput>> ReadManyAsync(
        Guid vehicleId,
        IReadOnlyCollection<Guid> incomeIds,
        CancellationToken cancellationToken)
    {
        if (incomeIds.Count == 0)
        {
            return [];
        }

        List<IncomeOutput> outputs = await incomes.Query()
            .Where(income => income.VehicleId == vehicleId && incomeIds.Contains(income.Id))
            .Select(income => new IncomeOutput(
                income.Id,
                income.VehicleId,
                income.Type,
                income.Amount,
                income.Date,
                income.RentedFrom,
                income.RentedTo,
                income.PersonId,
                income.Person == null ? null : income.Person.FullName,
                income.Km,
                income.Note))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, IncomeOutput> byId = outputs.ToDictionary(output => output.Id);

        return byId;
    }

    public async Task<IncomeOutput> ReadAsync(Guid vehicleId, Guid incomeId, CancellationToken cancellationToken)
    {
        Dictionary<Guid, IncomeOutput> outputs = await ReadManyAsync(vehicleId, [incomeId], cancellationToken);

        return outputs[incomeId];
    }
}
