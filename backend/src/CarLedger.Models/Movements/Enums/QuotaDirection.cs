namespace CarLedger.Models.Movements;

/// <summary>
/// Whether a fixed quota is paid to the user or by the user (KB §7.3).
/// </summary>
public enum QuotaDirection
{
    Incoming,
    Outgoing
}
