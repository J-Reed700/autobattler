using System.Text.Json.Nodes;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class ContentValidatorTests
{
    private const string ValidEffectKey = "damage_target";
    private const int EffectAmount = 3;
    private const int CardCost = 1;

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
        string dataCopy = CopyDataDirectory();
        try
        {
            string relicsPath = Path.Combine(dataCopy, "relics.json");
            JsonArray relics = JsonNode.Parse(File.ReadAllText(relicsPath))!.AsArray();
            JsonNode duplicate = relics[0]!.DeepClone();
            string duplicateId = duplicate["id"]!.GetValue<string>();
            relics.Add(duplicate);
            File.WriteAllText(relicsPath, relics.ToJsonString());

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => JsonContentCatalog.LoadFromDirectory(dataCopy));

            Assert.Contains($"'{duplicateId}'", error.Message, StringComparison.Ordinal);
            Assert.Contains("relics.json", error.Message, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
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

    private static TriggerDefinition Trigger(string id, string eventKind, EffectSpec effect) =>
        new(new AugmentDefId(id), id, string.Empty, eventKind, TriggerPriority.Augment,
            OwnerOnly: true, AlliedOnly: false, Effects: [effect]);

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
