using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Legal;

/// <summary>
/// Reads a vehicle of the acting user and resolves which documents apply to it today, joined with its stored payments.
/// Shared by the obligations list, the payment and the legal monthly cost of the vehicle detail.
/// </summary>
public class VehicleObligationsReader(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<VehicleModality> vehicleModalities,
    IReadOnlyRepository<Obligation> obligations,
    LegalRules legalRules,
    VehicleRules vehicleRules)
{
    /// <summary>
    /// Null when the vehicle does not exist or belongs to another user.
    /// </summary>
    public async Task<VehicleObligations?> ReadAsync(Guid actorId, Guid vehicleId, DateOnly today, CancellationToken cancellationToken)
    {
        Dictionary<Guid, VehicleObligations> byVehicle = await ReadManyAsync(actorId, [vehicleId], today, cancellationToken);
        VehicleObligations? result = byVehicle.GetValueOrDefault(vehicleId);

        return result;
    }

    /// <summary>
    /// The same for several vehicles of the acting user with three queries; another user's vehicles are left out.
    /// </summary>
    public async Task<Dictionary<Guid, VehicleObligations>> ReadManyAsync(
        Guid actorId,
        IReadOnlyCollection<Guid> vehicleIds,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        List<Vehicle> wanted = await vehicles.Query()
            .Include(candidate => candidate.RegistrationMunicipality!)
            .ThenInclude(municipality => municipality.Department)
            .Where(candidate => vehicleIds.Contains(candidate.Id) && candidate.UserId == actorId)
            .ToListAsync(cancellationToken);
        List<Guid> ownIds = wanted.Select(vehicle => vehicle.Id).ToList();

        Dictionary<Guid, Modality> currentModalities = await vehicleModalities.Query()
            .Where(modality => ownIds.Contains(modality.VehicleId) && modality.ValidTo == null)
            .Select(modality => new { modality.VehicleId, modality.Modality })
            .ToDictionaryAsync(modality => modality.VehicleId, modality => modality.Modality, cancellationToken);

        List<Obligation> records = await obligations.Query()
            .Where(obligation => obligation.VehicleId != null && ownIds.Contains(obligation.VehicleId.Value))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, VehicleObligations> byVehicle = [];
        foreach (Vehicle vehicle in wanted)
        {
            Modality? currentModality = currentModalities.TryGetValue(vehicle.Id, out Modality modality) ? modality : null;
            LegalVehicleProfile profile = BuildProfile(vehicle, currentModality);
            List<LegalRule> rules = ResolveLegalRules.Resolve(legalRules, profile, today);

            List<VehicleObligation> items = [];
            foreach (LegalRule rule in rules)
            {
                Obligation? record = records.FirstOrDefault(obligation => obligation.VehicleId == vehicle.Id && obligation.Type == rule.Obligation);
                DateOnly? nextDueDate = record?.NextDueDate ?? CalculateObligationDueDate.FirstDueDate(rule, profile);
                items.Add(new VehicleObligation(rule, record, nextDueDate));
            }

            byVehicle[vehicle.Id] = new VehicleObligations(vehicle.Id, profile, items);
        }

        return byVehicle;
    }

    private LegalVehicleProfile BuildProfile(Vehicle vehicle, Modality? currentModality)
    {
        VehicleTypeRule typeRule = vehicleRules.Types.First(type => type.Code == vehicle.Type);
        LegalVehicleProfile profile = new(
            vehicle.Type,
            typeRule.Group,
            vehicle.Service,
            currentModality,
            vehicle.DisplacementCc,
            vehicle.Year,
            vehicle.RegistrationDate,
            vehicle.RegistrationMunicipality!.Department!.DaneCode,
            vehicle.RegistrationMunicipality.DaneCode);

        return profile;
    }
}
