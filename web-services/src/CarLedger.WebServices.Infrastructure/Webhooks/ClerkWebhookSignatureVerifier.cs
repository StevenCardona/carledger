using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.Infrastructure.Webhooks;

/// <summary>
/// Svix signature check using BCL HMAC-SHA256 (no extra NuGet; library-docs approved set).
/// </summary>
public sealed class ClerkWebhookSignatureVerifier(
    IOptions<ClerkWebhookOptions> options) : IClerkWebhookSignatureVerifier
{
    private static readonly TimeSpan MaxSkew = TimeSpan.FromMinutes(5);

    public bool TryVerify(
        string? svixId,
        string? svixTimestamp,
        string? svixSignature,
        ReadOnlySpan<byte> body)
    {
        var secret = options.Value.WebhookSecret;
        if (string.IsNullOrWhiteSpace(secret)
            || string.IsNullOrWhiteSpace(svixId)
            || string.IsNullOrWhiteSpace(svixTimestamp)
            || string.IsNullOrWhiteSpace(svixSignature))
        {
            return false;
        }

        if (!long.TryParse(svixTimestamp, NumberStyles.Integer, CultureInfo.InvariantCulture, out var unixSeconds))
        {
            return false;
        }

        var timestamp = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        if (Math.Abs((DateTimeOffset.UtcNow - timestamp).TotalSeconds) > MaxSkew.TotalSeconds)
        {
            return false;
        }

        byte[] keyBytes;
        try
        {
            keyBytes = DecodeWhsec(secret.Trim());
        }
        catch (FormatException)
        {
            return false;
        }

        var signedContent = $"{svixId}.{svixTimestamp}.{Encoding.UTF8.GetString(body)}";
        var signedBytes = Encoding.UTF8.GetBytes(signedContent);
        var expected = HMACSHA256.HashData(keyBytes, signedBytes);

        foreach (var part in svixSignature.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var segments = part.Split(',', 2);
            if (segments.Length != 2 || !segments[0].Equals("v1", StringComparison.Ordinal))
            {
                continue;
            }

            byte[] provided;
            try
            {
                provided = Convert.FromBase64String(segments[1]);
            }
            catch (FormatException)
            {
                continue;
            }

            if (CryptographicOperations.FixedTimeEquals(expected, provided))
            {
                return true;
            }
        }

        return false;
    }

    private static byte[] DecodeWhsec(string secret)
    {
        const string prefix = "whsec_";
        var raw = secret.StartsWith(prefix, StringComparison.Ordinal)
            ? secret[prefix.Length..]
            : secret;
        return Convert.FromBase64String(raw);
    }
}
