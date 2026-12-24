namespace CarLedger.Application.Movements;

/// <summary>
/// The receipt saved for a fuel log or expense.
/// </summary>
public record ReceiptOutput(Guid ReceiptId, string ContentType);
