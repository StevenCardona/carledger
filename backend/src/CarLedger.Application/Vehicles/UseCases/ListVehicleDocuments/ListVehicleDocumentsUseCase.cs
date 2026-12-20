using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ListVehicleDocuments;

/// <summary>
/// The registration cards of a vehicle, newest first (KB §5.5): a new card never replaces the old one.
/// </summary>
public class ListVehicleDocumentsUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<Document> documents)
{
    public async Task<Result<IReadOnlyList<VehicleDocumentOutput>>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<IReadOnlyList<VehicleDocumentOutput>>.Failure(VehicleErrors.NotFound());
        }

        List<VehicleDocumentOutput> cards = await documents.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.Vehicle
                && document.OwnerId == vehicleId
                && document.Type == DocumentType.RegistrationCard
                && document.ConfirmedAt != null)
            .OrderByDescending(document => document.ConfirmedAt)
            .Select(document => new VehicleDocumentOutput(document.Id, document.UploadedAt, document.IsCurrent))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<VehicleDocumentOutput>>.Success(cards);
    }
}
