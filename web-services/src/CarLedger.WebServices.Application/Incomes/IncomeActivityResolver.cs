using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Incomes;

/// <summary>
/// Resolves the activity id for create/update income: the explicit one, otherwise the current open
/// activity. A vehicle without activity (personal) simply yields <c>null</c>: it never fails.
/// </summary>
internal static class IncomeActivityResolver
{
    public static async Task<Result<Guid?>> ResolveAsync(
        IReadOnlyRepository<VehicleActivity> activityReadRepository,
        Guid vehicleId,
        Guid? activityId,
        CancellationToken cancellationToken)
    {
        if (activityId is not null)
        {
            var activity = await activityReadRepository.GetByIdAsync(
                activityId.Value,
                cancellationToken);
            if (activity is null || activity.VehicleId != vehicleId)
            {
                return Result<Guid?>.Failure(
                    ResultStatus.ValidationError,
                    new Message(
                        "ACTIVITY_INVALID",
                        "Activity does not belong to this vehicle."));
            }

            return Result<Guid?>.Success(activity.Id);
        }

        var current = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == vehicleId && activity.EndedOn == null,
            cancellationToken);
        return Result<Guid?>.Success(current.FirstOrDefault()?.Id);
    }
}
