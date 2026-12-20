namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// The provider could not answer: timeout, rate limit, no credit, server error, invalid key or GPU failure.
/// </summary>
public sealed class AiUnavailableException(string message, Exception? innerException = null)
    : Exception(message, innerException)
{
}
