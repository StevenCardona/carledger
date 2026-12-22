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
        Vehicle? vehicle = await vehicles.Query()
            .Include(candidate => candidate.RegistrationMunicipality!)
            .ThenInclude(municipality => municipality.Department)
            .Where(candidate => candidate.Id == vehicleId && candidate.UserId == actorId)
            .FirstOrDefaultAsync(cancellationToken);
        if (vehicle is null)
        {
            return null;
        }

        Modality? currentModality = await vehicleModalities.Query()
            .Where(modality => modality.VehicleId == vehicleId && modality.ValidTo == null)
            .Select(modality => (Modality?)modality.Modality)
            .FirstOrDefaultAsync(cancellationToken);

        List<Obligation> records = await obligations.Query()
            .Where(obligation => obligation.VehicleId == vehicleId)
            .ToListAsync(cancellationToken);

        LegalVehicleProfile profile = BuildProfile(vehicle, currentModality);
        List<LegalRule> rules = ResolveLegalRules.Resolve(legalRules, profile, today);

        List<VehicleObligation> items = [];
        foreach (LegalRule rule in rules)
        {
            Obligation? record = records.FirstOrDefault(obligation => obligation.Type == rule.Obligation);
            DateOnly? nextDueDate = record?.NextDueDate ?? CalculateObligationDueDate.FirstDueDate(rule, profile);
            items.Add(new VehicleObligation(rule, record, nextDueDate));
        }

        VehicleObligations result = new(vehicle.Id, profile, items);

        return result;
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
