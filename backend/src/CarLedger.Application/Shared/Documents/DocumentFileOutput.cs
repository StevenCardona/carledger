namespace CarLedger.Application.Shared.Documents;

/// <summary>
/// A stored file ready to be sent to its owner.
/// </summary>
public record DocumentFileOutput(byte[] Content, string ContentType);
