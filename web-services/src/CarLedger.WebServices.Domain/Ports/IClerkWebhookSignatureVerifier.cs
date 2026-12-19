namespace CarLedger.WebServices.Domain.Ports;

/// <summary>Verifies Clerk webhook Svix signatures (F1-03).</summary>
public interface IClerkWebhookSignatureVerifier
{
    /// <summary>
    /// Returns true when the Svix headers and body match the configured webhook secret.
    /// </summary>
    bool TryVerify(
        string? svixId,
        string? svixTimestamp,
        string? svixSignature,
        ReadOnlySpan<byte> body);
}
