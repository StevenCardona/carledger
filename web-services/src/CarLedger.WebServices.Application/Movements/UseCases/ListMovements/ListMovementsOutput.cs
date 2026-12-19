using CarLedger.WebServices.Application.Movements.Models;

namespace CarLedger.WebServices.Application.Movements.UseCases.ListMovements;

public sealed class ListMovementsOutput
{
    public required IReadOnlyList<MovementItem> Items { get; init; }

    /// <summary>Null when there are no more rows.</summary>
    public string? NextCursor { get; init; }
}