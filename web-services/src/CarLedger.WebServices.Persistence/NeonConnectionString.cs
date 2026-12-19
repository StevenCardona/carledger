using System.Net;
using System.Net.Sockets;
using Npgsql;

namespace CarLedger.WebServices.Persistence;

/// <summary>
/// Windows/.NET GetAddrInfoEx often fails on Neon <c>ep-*</c> CNAME hosts while the
/// proxy hostname (<c>c-N.region.aws.neon.tech</c>) resolves. Fall back to an IPv4
/// literal so local Development can open Npgsql connections.
/// </summary>
internal static class NeonConnectionString
{
    public static string ResolveForWindowsDns(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(builder.Host)
            || !builder.Host.Contains("neon.tech", StringComparison.OrdinalIgnoreCase))
        {
            return connectionString;
        }

        if (TryResolve(builder.Host, out _))
        {
            return connectionString;
        }

        var dot = builder.Host.IndexOf('.', StringComparison.Ordinal);
        if (dot <= 0 || dot >= builder.Host.Length - 1)
        {
            return connectionString;
        }

        var proxyHost = builder.Host[(dot + 1)..];
        if (!TryResolve(proxyHost, out var ipv4) || ipv4 is null)
        {
            return connectionString;
        }

        builder.Host = ipv4.ToString();
        builder.TrustServerCertificate = true;
        return builder.ConnectionString;
    }

    private static bool TryResolve(string host, out IPAddress? ipv4)
    {
        ipv4 = null;
        try
        {
            var addresses = Dns.GetHostAddresses(host);
            ipv4 = Array.Find(
                addresses,
                address => address.AddressFamily == AddressFamily.InterNetwork);
            return ipv4 is not null;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
