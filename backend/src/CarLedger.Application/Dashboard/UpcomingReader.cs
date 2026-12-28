using CarLedger.Application.Legal;
using CarLedger.Application.Maintenance;
using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// Every Pendientes item of the acting user, computed on read (KB §11) and ordered by urgency: documents and the end of
/// useful life (BC-07), maintenance by date or km (BC-11), driver licences (BC-08) and quotas with debt (BC-10, always
/// Vencido). Items without data are left out.
/// </summary>
public class UpcomingReader(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<User> users,
    VehicleObligationsReader obligationsReader,
    MaintenancePlanReader planReader,
    FixedQuotaReader quotaReader)
{
    public async Task<List<UpcomingItemOutput>> ReadAsync(Guid actorId, CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        int alertLeadDays = await users.Query()
            .Where(user => user.Id == actorId)
            .Select(user => user.AlertLeadDays)
            .FirstAsync(cancellationToken);
        List<Vehicle> active = await vehicles.Query()
            .Include(vehicle => vehicle.RegistrationMunicipality)
            .Where(vehicle => vehicle.UserId == actorId && vehicle.Status == VehicleStatus.Active)
            .ToListAsync(cancellationToken);
        Dictionary<Guid, Vehicle> vehiclesById = active.ToDictionary(vehicle => vehicle.Id);
        List<Guid> vehicleIds = vehiclesById.Keys.ToList();

        List<UpcomingItemOutput> items = [];
        Dictionary<Guid, VehicleObligations> obligations = await obligationsReader.ReadManyAsync(actorId, vehicleIds, today, cancellationToken);
        foreach (VehicleObligations vehicleObligations in obligations.Values)
        {
            Vehicle vehicle = vehiclesById[vehicleObligations.VehicleId];
            foreach (VehicleObligation item in vehicleObligations.Items)
            {
                ObligationStatus status = CalculateObligationStatus.Calculate(item.NextDueDate, today, alertLeadDays);
                if (status == ObligationStatus.NoData)
                {
                    continue;
                }

                UpcomingKind kind = item.Rule.Obligation == ObligationType.UsefulLife ? UpcomingKind.UsefulLife : UpcomingKind.Obligation;
                items.Add(new UpcomingItemOutput(
                    kind, status, item.NextDueDate, null, vehicle.Id, vehicle.Plate, vehicle.RegistrationMunicipality!.Name, vehicle.Service,
                    item.Rule.Obligation, null, null, null, null, null, null, null, null, null));
            }
        }

        Dictionary<Guid, MaintenancePlanOutput> plans = await planReader.ReadManyAsync(actorId, active, cancellationToken);
        foreach (MaintenancePlanOutput plan in plans.Values)
        {
            Vehicle vehicle = vehiclesById[plan.VehicleId];
            foreach (MaintenancePlanItemOutput item in plan.Items.Where(item => item.IsActive && item.Status != ObligationStatus.NoData))
            {
                items.Add(new UpcomingItemOutput(
                    UpcomingKind.Maintenance, item.Status, item.NextDate ?? item.DueDate, item.RemainingKm, vehicle.Id, vehicle.Plate,
                    vehicle.RegistrationMunicipality!.Name, vehicle.Service, null, item.MaintenanceTypeId, item.Name, null, null, null, null, null, null, null));
            }
        }

        List<Person> drivers = await people.Query()
            .Where(person => person.UserId == actorId && person.Status == PersonStatus.Active && !person.IsGenericClient)
            .ToListAsync(cancellationToken);
        foreach (Person person in drivers)
        {
            IEnumerable<LicenceCategory> categories = person.LicenceCategories ?? [];
            foreach (LicenceCategory category in categories.Where(category => category.ExpiryDate is not null))
            {
                ObligationStatus status = CalculateObligationStatus.Calculate(category.ExpiryDate, today, alertLeadDays);
                items.Add(new UpcomingItemOutput(
                    UpcomingKind.Licence, status, category.ExpiryDate, null, null, null, null, null, null,
                    null, null, person.Id, person.FullName, category.Category, null, null, null, null));
            }
        }

        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => vehicleIds.Contains(quota.VehicleId)),
            cancellationToken);
        foreach (FixedQuotaWithStanding quota in quotas.Where(quota => quota.Standing.Balance > 0))
        {
            FixedQuotaOutput summary = FixedQuotaReader.ToOutput(quota);
            Vehicle vehicle = vehiclesById[quota.Quota.VehicleId];
            items.Add(new UpcomingItemOutput(
                UpcomingKind.Quota, ObligationStatus.Overdue, summary.OwedDates.FirstOrDefault(), null, vehicle.Id, vehicle.Plate,
                vehicle.RegistrationMunicipality!.Name, vehicle.Service, null, null, null, quota.Quota.PersonId, summary.PersonName, null, quota.Quota.Id, quota.Quota.Direction, summary.CounterpartyName,
                summary.Balance));
        }

        List<UpcomingItemOutput> ordered = items
            .OrderBy(item => item.Status)
            .ThenBy(item => item.DueDate ?? DateOnly.MaxValue)
            .ThenBy(item => item.RemainingKm ?? int.MaxValue)
            .ThenBy(item => item.Plate ?? item.PersonName)
            .ToList();

        return ordered;
    }
}
