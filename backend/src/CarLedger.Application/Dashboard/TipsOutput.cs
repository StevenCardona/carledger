namespace CarLedger.Application.Dashboard;

/// <summary>
/// At most one tip (null when there is none to show).
/// </summary>
public record TipsOutput(TipOutput? Tip);
