using System.Security.Cryptography;
using System.Text;

namespace CarLedger.WebServices.Application.Vehicles.Access;

internal static class InviteToken
{
    public static string CreateRaw()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public static string Hash(string rawToken)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken.Trim()));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
