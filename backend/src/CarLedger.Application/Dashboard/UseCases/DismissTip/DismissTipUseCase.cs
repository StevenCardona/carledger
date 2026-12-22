using CarLedger.Application.Shared.Results;
using CarLedger.Database.Dashboard;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Dashboard;

namespace CarLedger.Application.Dashboard.UseCases.DismissTip;

/// <summary>
/// Closes a tip for good: the same key is never offered again. Closing it twice is fine.
/// </summary>
public class DismissTipUseCase(IRepository<DismissedTip> dismissedTips, IUnitOfWork unitOfWork)
{
    public async Task<Result> ExecuteAsync(Guid actorId, string? key, CancellationToken cancellationToken)
    {
        string tipKey = key?.Trim() ?? string.Empty;
        bool isValidKey = tipKey.Length is > 0 and <= DismissedTipLimits.MaxKeyLength && tipKey.Contains(':');
        if (!isValidKey)
        {
            return Result.Failure(DashboardErrors.InvalidTipKey());
        }

        bool isDismissed = await dismissedTips.AnyAsync(tip => tip.UserId == actorId && tip.TipKey == tipKey, cancellationToken);
        if (!isDismissed)
        {
            dismissedTips.Add(new DismissedTip { UserId = actorId, TipKey = tipKey });
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }
}
