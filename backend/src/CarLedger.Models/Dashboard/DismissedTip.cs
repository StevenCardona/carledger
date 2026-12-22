using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Dashboard;

/// <summary>
/// A tip the user closed. The key names the situation (e.g. <c>soat-soon:{vehicleId}:{dueDate}</c>), so the same tip
/// never comes back and a new situation is a new tip.
/// </summary>
public class DismissedTip : AppendOnlyEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public string TipKey { get; set; } = string.Empty;
}
