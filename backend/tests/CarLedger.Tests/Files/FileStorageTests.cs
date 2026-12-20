using CarLedger.Infrastructure.Files;
using CarLedger.Tests.Shared;
using Microsoft.Extensions.Options;

namespace CarLedger.Tests.Files;

public class FileStorageTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "carledger-tests-" + Guid.NewGuid().ToString("N"));
    private readonly FileStorage storage;

    public FileStorageTests()
    {
        FileStorageSettings settings = new() { RootPath = folder };
        storage = new FileStorage(TestKeys.CreateProtector(), Options.Create(settings), Path.GetTempPath());
    }

    [Fact]
    public async Task SaveAsync_StoresTheFileEncrypted_AndReadAsyncReturnsTheOriginal()
    {
        byte[] picture = [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4, 5, 6, 7, 8];

        string fileKey = await storage.SaveAsync(picture, CancellationToken.None);

        byte[] onDisk = await File.ReadAllBytesAsync(Path.Combine(folder, fileKey + ".bin"));
        Assert.NotEqual(picture, onDisk[..picture.Length]);
        Assert.False(onDisk.AsSpan().IndexOf(picture) >= 0);

        byte[]? content = await storage.ReadAsync(fileKey, CancellationToken.None);
        Assert.Equal(picture, content);
    }

    [Fact]
    public async Task SaveAsync_UsesRandomNames()
    {
        string first = await storage.SaveAsync([1, 2, 3], CancellationToken.None);
        string second = await storage.SaveAsync([1, 2, 3], CancellationToken.None);

        Assert.NotEqual(first, second);
        Assert.Equal(32, first.Length);
    }

    [Fact]
    public async Task ReadAsync_ReturnsNullForAFileThatDoesNotExist()
    {
        byte[]? content = await storage.ReadAsync(new string('a', 32), CancellationToken.None);

        Assert.Null(content);
    }

    [Theory]
    [InlineData("../secret")]
    [InlineData("short")]
    [InlineData("ABCDEFABCDEFABCDEFABCDEFABCDEFAB")]
    public async Task ReadAsync_RejectsKeysThatAreNotRandomNames(string fileKey)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => storage.ReadAsync(fileKey, CancellationToken.None));
    }

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
