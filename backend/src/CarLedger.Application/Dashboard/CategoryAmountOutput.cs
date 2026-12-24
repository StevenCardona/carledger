namespace CarLedger.Application.Dashboard;

/// <summary>
/// What went out in one expense category ("¿En qué se fue la plata?").
/// </summary>
public record CategoryAmountOutput(string Code, string Name, decimal Amount);
