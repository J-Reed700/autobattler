using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests.Validation;

/// <summary>
/// Mutant-killing tests for strict content JSON loading, non-blank display text, explicit-null rejection,
/// unknown-key edge cases, and non-short-circuiting augment event errors.
/// </summary>
public sealed class ContentLoadingHardeningTests
{
    [Theory]
    [InlineData("cards.json card_railgunner set /cardType \"unit\"")]
    [InlineData("cards.json card_railgunner set /cardType \"uNiT\"")]
    [InlineData("cards.json card_railgunner set /cardType \"Order, Augment\"")]
    [InlineData("cards.json card_railgunner set /cardType 0")]
    [InlineData("units.json bone_drone set /swarmSummonFor \"Player\"")]
    [InlineData("units.json bone_drone set /swarmSummonFor \"ENEMY\"")]
    [InlineData("units.json bone_drone set /swarmSummonFor \"player, enemy\"")]
    [InlineData("units.json bone_drone set /swarmSummonFor 0")]
    public void ContentEnumConverterRejectsWrongCaseCommaCombinedAndIntegers(string edit)
    {
        Assert.Throws<InvalidDataException>(() => ContentEdits.ValidateEdited(edit));
    }

    [Theory]
    [InlineData("augments.json vaelis_pulse_aegis set /afterActivations null", "augments.json at $[")]
    [InlineData("augments.json vaelis_pulse_aegis set /fireOnce null", "augments.json at $[")]
    [InlineData("encounters.json enc_01_skirmish set /boardLayout null", "encounters.json at $[")]
    [InlineData("encounters.json enc_01_skirmish set /spawns/0/startingTier null", "encounters.json at $[")]
    [InlineData("units.json kinetic_grav_lancer set /footprint null", "units.json at $[")]
    [InlineData("units.json kinetic_grav_lancer set /traits null", "units.json at $[")]
    [InlineData("units.json kinetic_grav_lancer set /bossPhases null", "units.json at $[")]
    public void ExplicitNullOnOptionalFieldStopsTheLoadNamingFileAndPath(string edit, string expectedFile)
    {
        InvalidDataException error = Assert.Throws<InvalidDataException>(() => ContentEdits.ValidateEdited(edit));

        Assert.Contains(expectedFile, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void NullTopLevelArrayElementStopsTheLoadNamingFileAndIndex(int nullIndex)
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string cardsPath = Path.Combine(dataCopy, "cards.json");
            JsonArray cards = JsonNode.Parse(File.ReadAllText(cardsPath))!.AsArray();
            cards.Insert(nullIndex, null);
            File.WriteAllText(cardsPath, cards.ToJsonString());

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => JsonContentCatalog.LoadFromDirectory(dataCopy));

            Assert.Contains("cards.json", error.Message, StringComparison.Ordinal);
            Assert.Contains($"$[{nullIndex}]", error.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    [Fact]
    public void EmptyJsonKeyReportsUnknownFieldInsteadOfThrowingIndexOutOfRange()
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string cardsPath = Path.Combine(dataCopy, "cards.json");
            JsonArray cards = JsonNode.Parse(File.ReadAllText(cardsPath))!.AsArray();
            JsonObject card = cards.Select(static node => node!.AsObject())
                .First(static obj => obj["id"]!.GetValue<string>() == "card_railgunner");
            card[string.Empty] = 1;
            File.WriteAllText(cardsPath, cards.ToJsonString());

            ContentValidationReport report =
                ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(dataCopy));

            Assert.Contains(
                new ContentProblem(ContentProblemKind.UnknownField, "cards.json: Cards[card_railgunner].\"\"", string.Empty),
                report.Problems);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    [Theory]
    [InlineData("events.json evt_fractured_monolith set /title \" \"", "events.json: AnomalyEvents[evt_fractured_monolith].Title")]
    [InlineData("events.json evt_fractured_monolith set /description \"\"", "events.json: AnomalyEvents[evt_fractured_monolith].Description")]
    [InlineData("events.json evt_fractured_monolith set /choices/0/label \" \"", "events.json: AnomalyEvents[evt_fractured_monolith].Choices[0].Label")]
    [InlineData("events.json evt_fractured_monolith set /choices/0/resultText \"\"", "events.json: AnomalyEvents[evt_fractured_monolith].Choices[0].ResultText")]
    [InlineData("cards.json card_railgunner set /name \" \"", "cards.json: Cards[card_railgunner].Name")]
    [InlineData("cards.json card_railgunner set /description \"\"", "cards.json: Cards[card_railgunner].Description")]
    [InlineData("units.json kinetic_grav_lancer set /name \" \"", "units.json: Units[kinetic_grav_lancer].Name")]
    [InlineData("units.json kinetic_grav_lancer set /activeAbility/name \"\"", "units.json: Units[kinetic_grav_lancer].ActiveAbility.Name")]
    [InlineData("units.json kinetic_grav_lancer set /activeAbility/description \" \"", "units.json: Units[kinetic_grav_lancer].ActiveAbility.Description")]
    [InlineData("augments.json vaelis_pulse_aegis set /name \"\"", "augments.json: Augments[vaelis_pulse_aegis].Name")]
    [InlineData("augments.json vaelis_pulse_aegis set /description \" \"", "augments.json: Augments[vaelis_pulse_aegis].Description")]
    [InlineData("commanders.json vaelis set /name \" \"", "commanders.json: Commanders[vaelis].Name")]
    [InlineData("commanders.json vaelis set /description \"\"", "commanders.json: Commanders[vaelis].Description")]
    [InlineData("cosmetics.json cos_crown_scrapyard_halo set /name \"\"", "cosmetics.json: Cosmetics[cos_crown_scrapyard_halo].Name")]
    [InlineData("cosmetics.json cos_crown_scrapyard_halo set /description \" \"", "cosmetics.json: Cosmetics[cos_crown_scrapyard_halo].Description")]
    [InlineData("doctrines.json doctrine_shield_wall set /name \"\"", "doctrines.json: Doctrines[doctrine_shield_wall].Name")]
    [InlineData("doctrines.json doctrine_shield_wall set /description \" \"", "doctrines.json: Doctrines[doctrine_shield_wall].Description")]
    [InlineData("enchantments.json ench_vampiric set /name \" \"", "enchantments.json: Enchantments[ench_vampiric].Name")]
    [InlineData("enchantments.json ench_vampiric set /description \"\"", "enchantments.json: Enchantments[ench_vampiric].Description")]
    [InlineData("encounters.json enc_01_skirmish set /name \" \"", "encounters.json: Encounters[enc_01_skirmish].Name")]
    [InlineData("items.json item_vampiric_fang set /name \"\"", "items.json: Items[item_vampiric_fang].Name")]
    [InlineData("items.json item_vampiric_fang set /description \" \"", "items.json: Items[item_vampiric_fang].Description")]
    [InlineData("relics.json vanguard_core set /name \"\"", "relics.json: Relics[vanguard_core].Name")]
    [InlineData("relics.json vanguard_core set /description \" \"", "relics.json: Relics[vanguard_core].Description")]
    public void BlankRequiredDisplayTextReportsMissingField(string edit, string expectedLocation)
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(edit);

        Assert.Contains(
            new ContentProblem(ContentProblemKind.MissingField, expectedLocation, string.Empty),
            report.Problems);
    }

    [Fact]
    public void UnknownAugmentEventKindStillReportsMissingPriorityScopeAndEffects()
    {
        const string edits =
            "augments.json vaelis_pulse_aegis set /eventKind \"NoSuchEvent\" | " +
            "augments.json vaelis_pulse_aegis remove /priority | " +
            "augments.json vaelis_pulse_aegis remove /scope | " +
            "augments.json vaelis_pulse_aegis set /effects []";

        ContentValidationReport report = ContentEdits.ValidateEdited(edits);

        Assert.Equal(
            [
                "UnknownEventKind at augments.json: Augments[vaelis_pulse_aegis].EventKind: 'NoSuchEvent'",
                "MissingField at augments.json: Augments[vaelis_pulse_aegis].Priority",
                "MissingField at augments.json: Augments[vaelis_pulse_aegis].Scope",
                "TooFewEntries at augments.json: Augments[vaelis_pulse_aegis].Effects: '0, under the minimum of 1'"
            ],
            report.Problems.Select(static p => p.ToString()));
    }

    [Fact]
    public void DuplicateUnknownFieldInEffectObjectReportsUnknownFieldOnlyOnce()
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) =
            ContentEdits.LoadWithOrderEffects("""[{ "kind": "drawCards", "cards": 1, "extra": 1, "extra": 2 }]""");
        string expectedAt = $"cards.json: Cards[{cardId}].OrderEffects[0].Extra";

        Assert.Equal(
            [
                new ContentProblem(ContentProblemKind.DuplicateEffectField, expectedAt, "extra"),
                new ContentProblem(ContentProblemKind.UnknownField, expectedAt, "extra")
            ],
            content.Problems);
    }
}
