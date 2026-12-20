using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Models.Vehicles;

namespace CarLedger.Tests.Vehicles;

public class VerifyRegistrationCardTests
{
    private static readonly MustMatchRule MustMatch = new()
    {
        MustBeRead = ["plate", "vehicleClass", "service", "brand", "line", "year"],
        WhenRead = ["displacementCc", "fuel"]
    };

    [Fact]
    public void Verify_WhenEverythingMatches_IsValid()
    {
        CardVerification verification = VerifyRegistrationCard.Verify(CreateCard(), CreateForm(), MustMatch);

        Assert.True(verification.IsValid);
    }

    [Fact]
    public void Verify_IgnoresAccentsCapitalsAndSpaces()
    {
        RegistrationCardReading card = CreateCard();
        card.Brand = "  CHEVROLÉT ";
        card.Line = "SPARK   GT";
        RegistrationCardForm form = CreateForm() with { Brand = "Chevrolet", Line = "spark gt", Plate = "abc 123" };

        CardVerification verification = VerifyRegistrationCard.Verify(card, form, MustMatch);

        Assert.True(verification.IsValid);
    }

    [Fact]
    public void Verify_DoesNotMergeZeroAndLetterO_InThePlate()
    {
        RegistrationCardReading card = CreateCard();
        card.Plate = "ABO123";
        RegistrationCardForm form = CreateForm() with { Plate = "AB0123" };

        CardVerification verification = VerifyRegistrationCard.Verify(card, form, MustMatch);

        CardDifference difference = Assert.Single(verification.Differences);
        Assert.Equal("plate", difference.Field);
        Assert.Equal("ABO123", difference.CardValue);
        Assert.Equal("AB0123", difference.FormValue);
    }

    [Fact]
    public void Verify_WhenTheYearDiffers_ListsTheYearWithBothValues()
    {
        RegistrationCardForm form = CreateForm() with { Year = 2018 };

        CardVerification verification = VerifyRegistrationCard.Verify(CreateCard(), form, MustMatch);

        CardDifference difference = Assert.Single(verification.Differences);
        Assert.Equal("year", difference.Field);
        Assert.Equal("2019", difference.CardValue);
        Assert.Equal("2018", difference.FormValue);
    }

    [Fact]
    public void Verify_WhenAMustBeReadFieldWasNotRead_ReportsItAsUnread()
    {
        RegistrationCardReading card = CreateCard();
        card.Line = null;
        card.Plate = "";

        CardVerification verification = VerifyRegistrationCard.Verify(card, CreateForm(), MustMatch);

        Assert.Equal(["plate", "line"], verification.UnreadFields);
        Assert.False(verification.IsValid);
    }

    [Fact]
    public void Verify_WhenOptionalFieldsAreNotOnTheCard_DoesNotCompareThem()
    {
        RegistrationCardReading card = CreateCard();
        card.DisplacementCc = null;
        card.Fuel = null;
        RegistrationCardForm form = CreateForm() with { DisplacementCc = 999, Fuel = FuelType.Diesel };

        CardVerification verification = VerifyRegistrationCard.Verify(card, form, MustMatch);

        Assert.True(verification.IsValid);
    }

    [Fact]
    public void Verify_WhenTheCardShowsTheDisplacement_TheFormMustEqualIt()
    {
        RegistrationCardForm form = CreateForm() with { DisplacementCc = 1000 };

        CardVerification verification = VerifyRegistrationCard.Verify(CreateCard(), form, MustMatch);

        CardDifference difference = Assert.Single(verification.Differences);
        Assert.Equal("displacementCc", difference.Field);
        Assert.Equal("1197", difference.CardValue);
    }

    [Fact]
    public void Verify_WhenTheServiceDiffers_ItIsADifference()
    {
        RegistrationCardForm form = CreateForm() with { Service = ServiceType.Public };

        CardVerification verification = VerifyRegistrationCard.Verify(CreateCard(), form, MustMatch);

        Assert.Equal("service", Assert.Single(verification.Differences).Field);
    }

    [Theory]
    [InlineData("1.197", 1197)]
    [InlineData("1197 CC", 1197)]
    [InlineData("125", 125)]
    public void ParseDisplacement_ReadsTheNumber(string text, int expected)
    {
        Assert.Equal(expected, CardValueParser.ParseDisplacement(text));
    }

    [Theory]
    [InlineData("GASOLINA", FuelType.Gasoline)]
    [InlineData("DIESEL", FuelType.Diesel)]
    [InlineData("ACPM", FuelType.Diesel)]
    [InlineData("GAS NATURAL", FuelType.NaturalGas)]
    [InlineData("GASOLINA - GAS NATURAL", FuelType.GasolineNaturalGas)]
    [InlineData("ELÉCTRICO", FuelType.Electric)]
    [InlineData("HÍBRIDO", FuelType.Hybrid)]
    public void ParseFuel_UnderstandsTheCommonPrintedTexts(string text, FuelType expected)
    {
        Assert.Equal(expected, CardValueParser.ParseFuel(text));
    }

    [Fact]
    public void ParseFuel_ReturnsNullForTextItDoesNotKnow()
    {
        Assert.Null(CardValueParser.ParseFuel("OTRO"));
        Assert.Null(CardValueParser.ParseService("MIXTO"));
        Assert.Null(CardValueParser.ParseYear("19"));
    }

    private static RegistrationCardReading CreateCard()
    {
        RegistrationCardReading card = new()
        {
            Plate = "ABC123",
            VehicleClass = "AUTOMOVIL",
            ServiceType = "PARTICULAR",
            Brand = "CHEVROLET",
            Line = "SPARK GT",
            Model = "2019",
            DisplacementCc = "1197",
            Fuel = "GASOLINA"
        };

        return card;
    }

    private static RegistrationCardForm CreateForm()
    {
        RegistrationCardForm form = new("ABC123", "AUTOMOVIL", ServiceType.Private, "CHEVROLET", "SPARK GT", 2019, 1197, FuelType.Gasoline);

        return form;
    }
}
