namespace CarLedger.Application.Dashboard;

/// <summary>
/// "Lo que te toca pagar": what the user has to pay up to <see cref="To"/>, the total of the known amounts and whether some
/// amount is unknown.
/// </summary>
public record ForecastOutput(DateOnly From, DateOnly To, decimal Total, bool HasUnknownAmounts, IReadOnlyList<ForecastItemOutput> Items);
