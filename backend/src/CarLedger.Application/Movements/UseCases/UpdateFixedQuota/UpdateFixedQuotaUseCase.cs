using CarLedger.Application.Movements.UseCases.CreateFixedQuota;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.UpdateFixedQuota;

/// <summary>
/// Changes who and why of a fixed quota and its total. An ended quota is not changed.
/// </summary>
public class UpdateFixedQuotaUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FixedQuota> fixedQuotas,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<ExpenseConcept> expenseConcepts,
    IUnitOfWork unitOfWork,
    FixedQuotaReader quotaReader)
{
    public async Task<Result<FixedQuotaOutput>> ExecuteAsync(
        Guid actorId,
        Guid quotaId,
        UpdateFixedQuotaInput input,
        CancellationToken cancellationToken)
    {
        FixedQuota? quota = await FixedQuotaLookup.FindOwnAsync(fixedQuotas, vehicles, actorId, quotaId, cancellationToken);
        if (quota is null)
        {
            return Fail(QuotaErrors.NotFound());
        }

        if (quota.Status == QuotaStatus.Ended)
        {
            return Fail(QuotaErrors.Ended());
        }

        Error? partyError = await QuotaParty.CheckAsync(
            people, expenseConcepts, actorId, quota.Direction, input.PersonId, input.CounterpartyName, input.ExpenseConceptId, cancellationToken);
        if (partyError is not null)
        {
            return Fail(partyError);
        }

        if (CreateFixedQuotaUseCase.IsInvalidTotal(input.TotalQuotas))
        {
            return Fail(QuotaErrors.InvalidTotal());
        }

        QuotaParty.CopyTo(quota, input.PersonId, input.CounterpartyName, input.ExpenseConceptId);
        quota.TotalQuotas = input.TotalQuotas;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        FixedQuotaWithStanding saved = (await quotaReader.ReadOneAsync(actorId, quotaId, cancellationToken))!;
        FixedQuotaOutput output = FixedQuotaReader.ToOutput(saved);

        return Result<FixedQuotaOutput>.Success(output);
    }

    private static Result<FixedQuotaOutput> Fail(Error error)
    {
        return Result<FixedQuotaOutput>.Failure(error);
    }
}
