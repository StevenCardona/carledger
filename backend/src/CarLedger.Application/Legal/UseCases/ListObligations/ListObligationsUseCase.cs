using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Profile;

namespace CarLedger.Application.Legal.UseCases.ListObligations;

/// <summary>
/// The documents of a vehicle ("Documentos", D-29): what applies by type, service, modality and city of registration,
/// with status by the user's alert lead days (KB §11), next due date, estimate or "Sin datos", and source.
/// </summary>
public class ListObligationsUseCase(VehicleObligationsReader obligationsReader, IReadOnlyRepository<User> users)
{
    public async Task<Result<List<ObligationOutput>>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        VehicleObligations? vehicleObligations = await obligationsReader.ReadAsync(actorId, vehicleId, today, cancellationToken);
        if (vehicleObligations is null)
        {
            return Result<List<ObligationOutput>>.Failure(VehicleErrors.NotFound());
        }

        User user = (await users.GetByIdAsync(actorId, cancellationToken))!;

        List<ObligationOutput> outputs = vehicleObligations.Items
            .Select(item => ObligationOutput.From(item, today, user.AlertLeadDays))
            .ToList();

        return Result<List<ObligationOutput>>.Success(outputs);
    }
}
