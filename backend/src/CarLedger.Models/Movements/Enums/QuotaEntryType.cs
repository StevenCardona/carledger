namespace CarLedger.Models.Movements;

/// <summary>
/// Exception recorded against a fixed quota; the normal case is never recorded (KB §7.3).
/// </summary>
public enum QuotaEntryType
{
    NotPaid,
    PartialPayment,
    NotApplicable,
    DebtPayment,
    Forgiveness
}
