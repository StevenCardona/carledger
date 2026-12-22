using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard.UseCases.ListUpcoming;

/// <summary>
/// Pendientes with its filters and counts. By default only Vencido and Por vencer (D-32).
/// </summary>
public class ListUpcomingUseCase(IReadOnlyRepository<Vehicle> vehicles, UpcomingReader upcomingReader)
{
    private static readonly Dictionary<string, ObligationStatus> StatusNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["overdue"] = ObligationStatus.Overdue,
        ["soon"] = ObligationStatus.DueSoon,
        ["ok"] = ObligationStatus.UpToDate
    };

    public async Task<Result<UpcomingOutput>> ExecuteAsync(Guid actorId, ListUpcomingInput input, CancellationToken cancellationToken)
    {
        HashSet<ObligationStatus>? statuses = ParseStatuses(input.Status ?? "overdue,soon");
        if (statuses is null)
        {
            return Result<UpcomingOutput>.Failure(DashboardErrors.InvalidFilter("status"));
        }

        HashSet<UpcomingKind>? kinds = ParseKinds(input.Kind);
        if (kinds is null)
        {
            return Result<UpcomingOutput>.Failure(DashboardErrors.InvalidFilter("kind"));
        }

        if (input.VehicleId is not null)
        {
            bool isOwnVehicle = await vehicles.AnyAsync(
                vehicle => vehicle.Id == input.VehicleId && vehicle.UserId == actorId,
                cancellationToken);
            if (!isOwnVehicle)
            {
                return Result<UpcomingOutput>.Failure(VehicleErrors.NotFound());
            }
        }

        List<UpcomingItemOutput> all = await upcomingReader.ReadAsync(actorId, cancellationToken);
        int badge = all.Count(item => item.Status is ObligationStatus.Overdue or ObligationStatus.DueSoon);
        List<UpcomingItemOutput> ofVehicle = input.VehicleId is null
            ? all
            : all.Where(item => item.VehicleId == input.VehicleId).ToList();

        List<UpcomingItemOutput> ofKinds = ofVehicle.Where(item => kinds.Contains(item.Kind)).ToList();
        List<UpcomingItemOutput> ofStatuses = ofVehicle.Where(item => statuses.Contains(item.Status)).ToList();
        List<UpcomingItemOutput> items = ofKinds.Where(item => statuses.Contains(item.Status)).ToList();

        UpcomingStatusCounts byStatus = new(
            ofKinds.Count(item => item.Status == ObligationStatus.Overdue),
            ofKinds.Count(item => item.Status == ObligationStatus.DueSoon),
            ofKinds.Count(item => item.Status == ObligationStatus.UpToDate));
        UpcomingKindCounts byKind = new(
            ofStatuses.Count(item => item.Kind == UpcomingKind.Obligation),
            ofStatuses.Count(item => item.Kind == UpcomingKind.Maintenance),
            ofStatuses.Count(item => item.Kind == UpcomingKind.Licence),
            ofStatuses.Count(item => item.Kind == UpcomingKind.UsefulLife),
            ofStatuses.Count(item => item.Kind == UpcomingKind.Quota));
        UpcomingOutput output = new(items, byStatus, byKind, badge);

        return Result<UpcomingOutput>.Success(output);
    }

    private static HashSet<ObligationStatus>? ParseStatuses(string text)
    {
        HashSet<ObligationStatus> statuses = [];
        foreach (string name in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!StatusNames.TryGetValue(name, out ObligationStatus status))
            {
                return null;
            }

            statuses.Add(status);
        }

        return statuses.Count == 0 ? null : statuses;
    }

    private static HashSet<UpcomingKind>? ParseKinds(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Enum.GetValues<UpcomingKind>().ToHashSet();
        }

        HashSet<UpcomingKind> kinds = [];
        foreach (string name in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            bool isKnown = Enum.TryParse(name, true, out UpcomingKind kind) && Enum.IsDefined(kind);
            if (!isKnown)
            {
                return null;
            }

            kinds.Add(kind);
        }

        return kinds;
    }
}
