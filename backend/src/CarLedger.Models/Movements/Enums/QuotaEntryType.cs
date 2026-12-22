namespace CarLedger.Models.Movements;

/// <summary>
/// What happened with a fixed quota. The first five are the exceptions the user records (KB §7.3); every other
/// quota is assumed paid. AmountChange, Pause and Resume record the quota's own changes, so earlier periods keep
/// what applied to them.
/// </summary>
public enum QuotaEntryType
{
    NotPaid,
    PartialPayment,
    NotApplicable,
    DebtPayment,
    Forgiveness,
    AmountChange,
    Pause,
    Resume
}
