namespace CarLedger.WebServices.Application.Movements.UseCases.ListMovements;

public sealed class ListMovementsInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid? VehicleId { get; set; }

    public DateOnly? From { get; set; }

    public DateOnly? To { get; set; }

    /// <summary><c>all</c> (default), <c>expense</c> (excludes fuel), <c>fuel</c> or <c>income</c>.</summary>
    public string? Type { get; set; }

    /// <summary>Default 20, max 100.</summary>
    public int? Limit { get; set; }

    /// <summary>Opaque cursor returned as <c>nextCursor</c>.</summary>
    public string? Cursor { get; set; }
}