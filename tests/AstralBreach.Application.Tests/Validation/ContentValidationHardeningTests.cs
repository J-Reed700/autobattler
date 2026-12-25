using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Validation;

/// <summary>
/// Mutant-killing tests for the five content-validation checks added in Phase 1A.
/// </summary>
public sealed class ContentValidationHardeningTests
{
    private static EditableContentCatalog Real() => EditableContentCatalog.CopyOf(ShippedContent.Catalog);

    private static ContentValidationReport Validate(EditableContentCatalog catalog, params ContentProblem[] loadProblems) =>
        ContentValidator.CreateDefault()
            .Validate(new LoadedContent<EditableContentCatalog>(catalog, loadProblems, TestHelpers.RealSources()));

    [Fact]
    public void EmptyAnomalyEventsSectionReportsTooFewEntries()
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            File.WriteAllText(Path.Combine(dataCopy, "events.json"), "[]");
            ContentValidationReport report =
                ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(dataCopy));

            Assert.Equal(
                [new ContentProblem(ContentProblemKind.TooFewEntries, "events.json: AnomalyEvents", "0, under the minimum of 1")],
                report.Problems);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    [Fact]
    public void CommanderWithNonCommanderUnitClassReportsInvalidCommanderUnit()
    {
        EditableContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        UnitDefinition nonCommander = catalog.Units.Values.First(static u => u.Profile.UnitClass != UnitClass.Commander);
        catalog.Put(commander with { UnitDefId = nonCommander.Id });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(
                ContentProblemKind.InvalidCommanderUnit,
                $"commanders.json: Commanders[{commander.Id.Value}].UnitDefId",
                $"{nonCommander.Id.Value} ({nonCommander.Profile.UnitClass})"),
            report.Problems);
    }

    [Fact]
    public void CommanderWithMultiHexFootprintReportsInvalidCommanderUnit()
    {
        EditableContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);
        catalog.Put(commanderUnit with { Profile = commanderUnit.Profile with { Footprint = UnitFootprint.ColossalDiamond } });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(
                ContentProblemKind.InvalidCommanderUnit,
                $"commanders.json: Commanders[{commander.Id.Value}].UnitDefId",
                $"{commanderUnit.Id.Value} ({UnitFootprint.ColossalDiamond})"),
            report.Problems);
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    public void DeployCardPointingToMultiHexUnitReportsInvalidDeployUnit(CardType cardType)
    {
        EditableContentCatalog catalog = Real();
        CardDefinition card = catalog.Cards.Values.First(c => c.Play.CardType == cardType);
        UnitDefinition template = catalog.Units.Values.First(static u => u.Profile.UnitClass is not (UnitClass.Boss or UnitClass.Commander));
        UnitDefinition multiHex = template with
        {
            Id = new UnitDefId("zz_multi_hex_non_boss"),
            Profile = template.Profile with { Footprint = UnitFootprint.ColossalDiamond }
        };
        catalog.Put(multiHex);
        catalog.Put(card with { Play = card.Play with { DeployUnitDefId = multiHex.Id } });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(
                ContentProblemKind.InvalidDeployUnit,
                $"cards.json: Cards[{card.Id.Value}].DeployUnitDefId",
                $"{multiHex.Id.Value} ({UnitFootprint.ColossalDiamond})"),
            report.Problems);
    }

    [Theory]
    [InlineData(UnitClass.Boss)]
    [InlineData(UnitClass.Commander)]
    public void UnitCardPointingToBossOrCommanderReportsInvalidDeployUnit(UnitClass forbiddenClass)
    {
        EditableContentCatalog catalog = Real();
        CardDefinition card = catalog.Cards.Values.First(static c => c.Play.CardType == CardType.Unit);
        UnitDefinition forbidden = catalog.Units.Values.First(u => u.Profile.UnitClass == forbiddenClass && u.Profile.Footprint == UnitFootprint.Single);
        catalog.Put(card with { Play = card.Play with { DeployUnitDefId = forbidden.Id } });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(
                ContentProblemKind.InvalidDeployUnit,
                $"cards.json: Cards[{card.Id.Value}].DeployUnitDefId",
                $"{forbidden.Id.Value} ({forbiddenClass})"),
            report.Problems);
    }

    [Fact]
    public void LoaderRejectedUnitClassOrFootprintDoesNotDoubleReportInvalidCommanderOrDeployUnit()
    {
        EditableContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);
        catalog.Put(commanderUnit with
        {
            Profile = commanderUnit.Profile with
            {
                UnitClass = UnitClass.Champion,
                Footprint = UnitFootprint.ColossalDiamond
            }
        });
        var classProblem = new ContentProblem(ContentProblemKind.MissingField, $"units.json: Units[{commanderUnit.Id.Value}].UnitClass", string.Empty);
        var footprintProblem = new ContentProblem(ContentProblemKind.MissingField, $"units.json: Units[{commanderUnit.Id.Value}].Footprint", string.Empty);

        ContentValidationReport report = Validate(catalog, classProblem, footprintProblem);

        Assert.DoesNotContain(report.Problems, static p => p.Kind == ContentProblemKind.InvalidCommanderUnit);
    }

    [Fact]
    public void NegativeEmbersGrantedAndCommandPhaseEnergyBonusReportValueOutOfRange()
    {
        EditableContentCatalog catalog = Real();
        CardDefinition card = catalog.Cards.Values.First();
        UnitDefinition unit = catalog.Units.Values.First();
        catalog.Put(card with { Play = card.Play with { EmbersGranted = -1 } });
        catalog.Put(unit with { Kit = unit.Kit with { CommandPhaseEnergyBonus = -2 } });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(ContentProblemKind.ValueOutOfRange, $"cards.json: Cards[{card.Id.Value}].EmbersGranted", "-1"),
            report.Problems);
        Assert.Contains(
            new ContentProblem(ContentProblemKind.ValueOutOfRange, $"units.json: Units[{unit.Id.Value}].CommandPhaseEnergyBonus", "-2"),
            report.Problems);
    }

    [Fact]
    public void TwoSingleHexSpawnsOnSamePulseAndHexReportOverlapWhileDifferentPulsesPass()
    {
        EditableContentCatalog catalog = Real();
        UnitDefId singleUnit = catalog.Units.Values.First(static u => u.Profile.Footprint == UnitFootprint.Single && u.Profile.UnitClass != UnitClass.Boss).Id;
        catalog.Put(new EncounterDefinition(
            new EncounterDefId("zz_same_pulse_overlap"),
            "Same Pulse Overlap",
            [
                new EnemySpawnSpec(singleUnit, Col: 4, Row: 2, StartingTier: PromotionTiers.Base, SpawnPulse: 1),
                new EnemySpawnSpec(singleUnit, Col: 4, Row: 2, StartingTier: PromotionTiers.Base, SpawnPulse: 1)
            ],
            BattlefieldLayout.Standard7x6,
            EncounterTier.Skirmish));
        catalog.Put(new EncounterDefinition(
            new EncounterDefId("zz_diff_pulse_same_hex"),
            "Different Pulse Same Hex",
            [
                new EnemySpawnSpec(singleUnit, Col: 4, Row: 2, StartingTier: PromotionTiers.Base, SpawnPulse: 1),
                new EnemySpawnSpec(singleUnit, Col: 4, Row: 2, StartingTier: PromotionTiers.Base, SpawnPulse: 2)
            ],
            BattlefieldLayout.Standard7x6,
            EncounterTier.Skirmish));

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(
                ContentProblemKind.OverlappingSpawnFootprint,
                "encounters.json: Encounters[zz_same_pulse_overlap].Spawns[1]",
                "Spawns[0] at 4, 2"),
            report.Problems);
        Assert.DoesNotContain(
            report.Problems,
            static p => p.Location.Contains("zz_diff_pulse_same_hex", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(CardType.Order)]
    [InlineData(CardType.Augment)]
    public void OrderOrAugmentCardMissingArtKindReportsMissingField(CardType cardType)
    {
        EditableContentCatalog catalog = Real();
        CardDefinition card = catalog.Cards.Values.First(c => c.Play.CardType == cardType);
        catalog.Put(card with { ArtKind = null });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(ContentProblemKind.MissingField, $"cards.json: Cards[{card.Id.Value}].ArtKind", string.Empty),
            report.Problems);
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    public void UnitOrBannerCardWithArtKindReportsUnknownField(CardType cardType)
    {
        EditableContentCatalog catalog = Real();
        CardDefinition card = catalog.Cards.Values.First(c => c.Play.CardType == cardType);
        catalog.Put(card with { ArtKind = CardArtKind.OrderStrike });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(
            new ContentProblem(ContentProblemKind.UnknownField, $"cards.json: Cards[{card.Id.Value}].ArtKind", nameof(CardArtKind.OrderStrike)),
            report.Problems);
    }

    [Fact]
    public void ItemRelicAndUnitMissingVisualKindReportMissingField()
    {
        EditableContentCatalog catalog = Real();
        ItemDefinition item = catalog.Items.Values.First();
        RelicDefinition relic = catalog.Relics.Values.First();
        UnitDefinition unit = catalog.Units.Values.First();
        catalog.Put(item with { ArtKind = null });
        catalog.Put(relic with { ArtKind = null });
        catalog.Put(unit with { Profile = unit.Profile with { WeaponVfx = null } });

        ContentValidationReport report = Validate(catalog);

        Assert.Contains(new ContentProblem(ContentProblemKind.MissingField, $"items.json: Items[{item.Id.Value}].ArtKind", string.Empty), report.Problems);
        Assert.Contains(new ContentProblem(ContentProblemKind.MissingField, $"relics.json: Relics[{relic.Id.Value}].ArtKind", string.Empty), report.Problems);
        Assert.Contains(new ContentProblem(ContentProblemKind.MissingField, $"units.json: Units[{unit.Id.Value}].WeaponVfx", string.Empty), report.Problems);
    }
}
