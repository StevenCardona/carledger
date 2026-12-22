namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// The price of one single-type maintenance at a workshop, for the comparison.
/// </summary>
public record WorkshopPrice(Guid WorkshopId, string WorkshopName, DateOnly Date, DateTimeOffset CreatedAt, decimal Price);
