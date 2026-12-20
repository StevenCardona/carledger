using System.Reflection;
using System.Text.Json;

namespace CarLedger.Database.Seeding;

/// <summary>
/// Reads one of the JSON files of <c>Seeding/Data</c>, embedded in the assembly.
/// </summary>
internal static class SeedDataReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task<TData> ReadAsync<TData>(string fileName, CancellationToken cancellationToken)
    {
        Assembly assembly = typeof(SeedDataReader).Assembly;
        string resourceName = $"CarLedger.Database.Seeding.Data.{fileName}";

        await using Stream stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"The seed file {fileName} is not embedded in the assembly.");

        TData? seedData = await JsonSerializer.DeserializeAsync<TData>(stream, JsonOptions, cancellationToken);
        if (seedData is null)
        {
            throw new InvalidOperationException($"The seed file {fileName} is empty.");
        }

        return seedData;
    }
}
