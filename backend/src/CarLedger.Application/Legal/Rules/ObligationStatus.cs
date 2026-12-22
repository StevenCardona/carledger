namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// State of a document today. NoData: no due date is known yet ("Sin datos").
/// </summary>
public enum ObligationStatus
{
    Overdue,
    DueSoon,
    UpToDate,
    NoData
}
