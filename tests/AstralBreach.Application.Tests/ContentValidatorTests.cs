using System.Text.Json.Nodes;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class ContentValidatorTests
{
    private const string ValidEffectKey = "damage_target";
    private const int EffectAmount = 3;
    private const int CardCost = 1;
    private const string SmallDeckCommanderId = "zz_small_deck";

    [Fact]
    public void RealContentHasNoProblems()
    {
        JsonContentCatalog catalog = JsonContentCatalog.LoadFromDirectory(TestHelpers.ResolveDataDirectory());

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(catalog);

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
    }

    [Fact]
    public void BrokenCatalogReportsEveryProblemWithItsLocation()
    {
        SyntheticContentCatalog catalog = BuildBrokenCatalog(out UnitDefId aliasedUnitId);

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(catalog);

        ContentProblem[] expected =
        [
            new(ContentProblemKind.KeyMismatch, "Units[zz_alias]", aliasedUnitId.Value),
            new(ContentProblemKind.UnknownEventKind, "Augments[zz_broken_trigger].EventKind", "UnitExploded"),
            new(ContentProblemKind.DanglingReference, "Augments[zz_broken_trigger].Effects[0].SummonUnitDefId", "zz_missing_unit"),
            new(ContentProblemKind.MissingEventKind, "Augments[zz_silent_trigger].EventKind", string.Empty),
            new(ContentProblemKind.UnknownEffectKey, "Cards[zz_broken_order].OrderEffects[1].EffectKey", "not_a_real_effect"),
            new(ContentProblemKind.MissingReference, "Cards[zz_unit_card].DeployUnitDefId", string.Empty),
            new(ContentProblemKind.DanglingReference, "Encounters[zz_broken_encounter].Spawns[0].UnitDefId", "zz_ghost")
        ];
        Assert.Equal(expected, report.Problems);
    }

    [Fact]
    public void ANegativePrintedEnergyOrStarCostIsReported()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(TestHelpers.LoadRealCatalog());
        catalog.Put(new CardDefinition(new CardDefId("zz_negative_energy"), "Energy Refund", string.Empty,
            CardType.Order, EnergyCost: -1, CardTargetRule.None));
        catalog.Put(new CardDefinition(new CardDefId("zz_negative_stars"), "Star Refund", string.Empty,
            CardType.Order, CardCost, CardTargetRule.None, StarCost: -2));

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(catalog);

        ContentProblem[] expected =
        [
            new(ContentProblemKind.NegativeCost, "Cards[zz_negative_energy].EnergyCost", "-1"),
            new(ContentProblemKind.NegativeCost, "Cards[zz_negative_stars].StarCost", "-2")
        ];
        Assert.Equal(expected, report.Problems);
    }

    [Fact]
    public void AStarterDeckBelowTheLeastRunDeckIsReportedNamingTheMinimum()
    {
        SyntheticContentCatalog catalog = CatalogWithStarterDeckOf(RunAggregate.MinimumDeckSize - 1);

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(catalog);

        ContentProblem problem = Assert.Single(report.Problems);
        Assert.Equal(new ContentProblem(ContentProblemKind.TooFewEntries, $"Commanders[{SmallDeckCommanderId}].StarterDeckCardIds",
            $"{RunAggregate.MinimumDeckSize - 1}, under the minimum of {RunAggregate.MinimumDeckSize}"), problem);
        Assert.Contains($"the minimum of {RunAggregate.MinimumDeckSize}", problem.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void AStarterDeckOfExactlyTheLeastRunDeckPasses()
    {
        ContentValidationReport report = ContentValidator.CreateDefault().Validate(CatalogWithStarterDeckOf(RunAggregate.MinimumDeckSize));

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
    }

    [Fact]
    public void ThrowIfInvalidListsEveryProblemInTheMessage()
    {
        ContentValidationReport report = ContentValidator.CreateDefault().Validate(BuildBrokenCatalog(out _));

        ContentValidationException error = Assert.Throws<ContentValidationException>(report.ThrowIfInvalid);

        Assert.Equal(report.Problems, error.Problems);
        foreach (ContentProblem problem in report.Problems)
        {
            Assert.Contains(problem.ToString(), error.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void LoadingAFileWithADuplicateIdThrowsNamingFileAndId()
    {
        string duplicateId = string.Empty;

        InvalidDataException error = Assert.Throws<InvalidDataException>(() => LoadEditedContent("relics.json", relics =>
        {
            JsonNode duplicate = relics[0]!.DeepClone();
            duplicateId = duplicate["id"]!.GetValue<string>();
            relics.Add(duplicate);
        }));

        Assert.Contains($"'{duplicateId}'", error.Message, StringComparison.Ordinal);
        Assert.Contains("relics.json", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void LoadingAFileWithABlankIdThrowsNamingTheFile(string blankId)
    {
        InvalidDataException error = Assert.Throws<InvalidDataException>(
            () => LoadEditedContent("relics.json", relics => relics[0]!["id"] = blankId));

        Assert.Contains("Blank id", error.Message, StringComparison.Ordinal);
        Assert.Contains("relics.json", error.Message, StringComparison.Ordinal);
    }

    /// <summary>A blank reference names no entry, so the ID type refuses it while the content loads.</summary>
    [Fact]
    public void LoadingABlankReferenceThrowsNamingTheIdType()
    {
        InvalidIdException error = Assert.Throws<InvalidIdException>(
            () => LoadEditedContent("commanders.json", commanders => commanders[0]!["startingRelicId"] = string.Empty));

        Assert.Contains(nameof(RelicDefId), error.Message, StringComparison.Ordinal);
    }

    // Starts from the valid real content so the only problems are the ones injected here.
    private static SyntheticContentCatalog BuildBrokenCatalog(out UnitDefId aliasedUnitId)
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(TestHelpers.LoadRealCatalog());
        UnitDefinition someUnit = catalog.Units.Values.OrderBy(u => u.Id.Value, StringComparer.Ordinal).First();
        aliasedUnitId = someUnit.Id;

        catalog.PutUnderKey(new UnitDefId("zz_alias"), someUnit);
        catalog.Put(Trigger("zz_broken_trigger", "UnitExploded",
            new EffectSpec(ValidEffectKey, EffectAmount, SummonUnitDefId: new UnitDefId("zz_missing_unit"))));
        catalog.Put(Trigger("zz_silent_trigger", string.Empty, new EffectSpec(ValidEffectKey, EffectAmount)));
        catalog.Put(new CardDefinition(new CardDefId("zz_broken_order"), "Broken Order", string.Empty,
            CardType.Order, CardCost, CardTargetRule.None,
            OrderEffects: [new EffectSpec(ValidEffectKey, EffectAmount), new EffectSpec("not_a_real_effect")]));
        catalog.Put(new CardDefinition(new CardDefId("zz_unit_card"), "Unitless Unit", string.Empty,
            CardType.Unit, CardCost, CardTargetRule.DeployOrPromoteHex));
        catalog.Put(new EncounterDefinition(new EncounterDefId("zz_broken_encounter"), "Ghost Ambush", false,
            [new EnemySpawnSpec(new UnitDefId("zz_ghost"), 0, 0)]));
        return catalog;
    }

    /// <summary>The real content plus one commander, copied from a real one, whose starter deck holds <paramref name="cardCount"/> real cards.</summary>
    private static SyntheticContentCatalog CatalogWithStarterDeckOf(int cardCount)
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(TestHelpers.LoadRealCatalog());
        CommanderDefinition model = catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();
        catalog.Put(model with
        {
            Id = new CommanderDefId(SmallDeckCommanderId),
            StarterDeckCardIds = [.. model.StarterDeckCardIds.Take(cardCount)]
        });
        return catalog;
    }

    private static TriggerDefinition Trigger(string id, string eventKind, EffectSpec effect) =>
        new(new AugmentDefId(id), id, string.Empty, eventKind, TriggerPriority.Augment,
            OwnerOnly: true, AlliedOnly: false, Effects: [effect]);

    /// <summary>Loads a copy of the real content with <paramref name="edit"/> applied to the entries of one file.</summary>
    private static JsonContentCatalog LoadEditedContent(string fileName, Action<JsonArray> edit)
    {
        string dataCopy = CopyDataDirectory();
        try
        {
            string path = Path.Combine(dataCopy, fileName);
            JsonArray entries = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
            edit(entries);
            File.WriteAllText(path, entries.ToJsonString());
            return JsonContentCatalog.LoadFromDirectory(dataCopy);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    private static string CopyDataDirectory()
    {
        string source = TestHelpers.ResolveDataDirectory();
        string target = Path.Combine(Path.GetTempPath(), "astral-breach-data-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(target);
        foreach (string file in Directory.GetFiles(source, "*.json"))
        {
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        }

        return target;
    }
}
