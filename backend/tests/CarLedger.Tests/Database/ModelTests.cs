using CarLedger.Database;
using CarLedger.Database.Shared.Security;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarLedger.Tests.Database;

/// <summary>
/// Checks the relational model without a database: the same configuration is what the migration is built from.
/// </summary>
public class ModelTests
{
    private readonly IModel model = BuildModel();

    [Theory]
    [InlineData(typeof(User), nameof(User.IdentityDocumentNumber))]
    [InlineData(typeof(Vehicle), nameof(Vehicle.OwnerName))]
    [InlineData(typeof(Vehicle), nameof(Vehicle.OwnerDocumentNumber))]
    [InlineData(typeof(Person), nameof(Person.DocumentNumber))]
    [InlineData(typeof(Person), nameof(Person.LicenceNumber))]
    [InlineData(typeof(Document), nameof(Document.ReadFieldsJson))]
    [InlineData(typeof(Document), nameof(Document.DifferencesJson))]
    public void SensitiveColumn_IsStoredEncrypted(Type entityType, string propertyName)
    {
        IProperty property = model.FindEntityType(entityType)!.FindProperty(propertyName)!;

        ValueConverter? converter = property.GetValueConverter();

        Assert.NotNull(converter);
        object? stored = converter.ConvertToProvider("1234567890");
        Assert.NotEqual("1234567890", stored);
        Assert.DoesNotContain("1234567890", (string)stored!);
    }

    [Fact]
    public void ActivePlate_IsUniquePerAccount_AndOnlyWhileActive()
    {
        IEntityType vehicle = model.FindEntityType(typeof(Vehicle))!;

        IIndex plateIndex = vehicle.GetIndexes().Single(index => index.Properties.Select(p => p.Name).SequenceEqual(["UserId", "Plate"]));

        Assert.True(plateIndex.IsUnique);
        Assert.Contains("'Active'", plateIndex.GetFilter());
        Assert.Contains("deleted_at IS NULL", plateIndex.GetFilter());
    }

    [Fact]
    public void PersonDocument_IsUniquePerAccount_OnItsBlindIndex()
    {
        IEntityType person = model.FindEntityType(typeof(Person))!;

        IIndex documentIndex = person.GetIndexes().Single(index => index.Properties.Any(p => p.Name == nameof(Person.DocumentNumberHash)));

        Assert.True(documentIndex.IsUnique);
        Assert.Equal(["UserId", "DocumentType", "DocumentNumberHash"], documentIndex.Properties.Select(p => p.Name));
    }

    [Fact]
    public void Enums_AreStoredAsText()
    {
        IProperty status = model.FindEntityType(typeof(Vehicle))!.FindProperty(nameof(Vehicle.Status))!;

        Assert.Equal(typeof(string), status.GetProviderClrType() ?? status.GetValueConverter()!.ProviderClrType);
    }

    [Fact]
    public void ForeignKeys_NeverCascade()
    {
        IEnumerable<IForeignKey> cascading = model.GetEntityTypes()
            .SelectMany(entityType => entityType.GetForeignKeys())
            .Where(foreignKey => foreignKey.DeleteBehavior != DeleteBehavior.Restrict);

        Assert.Empty(cascading);
    }

    private static IModel BuildModel()
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model-only")
            .UseSnakeCaseNamingConvention()
            .Options;

        using AppDbContext context = new(options, TestKeys.CreateProtector());

        IModel designTimeModel = context.GetService<IDesignTimeModel>().Model;

        return designTimeModel;
    }
}
