using CarLedger.Application.Legal.Rules;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Legal;

public class LegalRulesLoaderTests
{
    [Fact]
    public void Load_TheRealFiles_GivesEachRuleItsJurisdiction()
    {
        LegalRule trafficLights = TestRules.Legal.All.Single(rule => rule.Id == "bogota.traffic-lights");

        Assert.Equal(JurisdictionLevel.Municipality, trafficLights.Jurisdiction.Level);
        Assert.Equal("11001", trafficLights.Jurisdiction.DaneCode);
        Assert.Equal("Bogotá D.C.", trafficLights.Jurisdiction.Name);
    }

    [Theory]
    [InlineData("\"obligation\": \"Soatt\"", "$.rules[0].obligation")]
    [InlineData("\"obligation\": \"Soat\", \"color\": \"red\"", "color")]
    public void Load_AWrongNationalFile_StopsWithTheFileAndTheField(string obligationJson, string expectedField)
    {
        string folder = CreateFolder(obligationJson, "\"verifiedOn\": \"2026-12-19\"");

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => LegalRulesLoader.Load(folder));

        Assert.Contains("national.json", exception.Message);
        Assert.Contains(expectedField, exception.Message);
    }

    [Fact]
    public void Load_ARuleWithoutVerifiedOn_StopsWithTheRuleIndex()
    {
        string folder = CreateFolder("\"obligation\": \"Soat\"", "\"sourceUrl\": \"https://example.org\"");

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => LegalRulesLoader.Load(folder));

        Assert.Contains("rules[0].verifiedOn", exception.Message);
    }

    [Fact]
    public void Load_AMunicipalityFileNotNamedByItsDaneCode_Stops()
    {
        string folder = CreateFolder("\"obligation\": \"Soat\"", "\"verifiedOn\": \"2026-12-19\"");
        string municipalities = Directory.CreateDirectory(Path.Combine(folder, "municipalities")).FullName;
        File.WriteAllText(Path.Combine(municipalities, "bogota.json"), "{ \"name\": \"Bogotá\", \"rules\": [] }");

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => LegalRulesLoader.Load(folder));

        Assert.Contains("DANE code", exception.Message);
    }

    private static string CreateFolder(string obligationJson, string lastFieldJson)
    {
        string folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "carledger-rules-" + Guid.NewGuid())).FullName;
        string json = $$"""
            {
              "name": "Colombia",
              "rules": [
                {
                  "id": "national.soat",
                  {{obligationJson}},
                  "filters": {},
                  "effect": { "periodMonths": 12 },
                  "source": "test",
                  "appliesTo": "Todos.",
                  "help": "Ayuda.",
                  {{lastFieldJson}}
                }
              ]
            }
            """;
        File.WriteAllText(Path.Combine(folder, "national.json"), json);

        return folder;
    }
}
