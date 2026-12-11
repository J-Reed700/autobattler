using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// What a run needs of content to be playable at all: every tier in every act, a boss that is one, stocked shops,
/// described anomalies with a stated result for each choice. Each check is held to its exact problem, so a check that
/// stops short of an act, a faction or a shelf, or reports twice, fails here.
/// </summary>
public sealed class RunPlayabilityChecksTests
{
    private const string EncountersSection = "encounters.json: Encounters";
    private const string CommandersSection = "commanders.json: Commanders";
    private const string MissingUnit = "zz_missing_unit";

    private static SyntheticContentCatalog Real() => SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);

    private static ContentProblem[] Problems(SyntheticContentCatalog catalog, params ContentProblemKind[] kinds) =>
        [.. ContentValidator.CreateDefault()
            .Validate(new LoadedContent<SyntheticContentCatalog>(catalog, [], TestHelpers.RealSources()))
            .Problems.Where(problem => kinds.Contains(problem.Kind))];

    [Theory]
    [InlineData(1, EncounterTier.Skirmish)]
    [InlineData(2, EncounterTier.Elite)]
    [InlineData(3, EncounterTier.Boss)]
    [InlineData(3, EncounterTier.Skirmish)]
    [InlineData(4, EncounterTier.Elite)]
    [InlineData(4, EncounterTier.Boss)]
    [InlineData(5, EncounterTier.Skirmish)]
    [InlineData(5, EncounterTier.Elite)]
    [InlineData(5, EncounterTier.Boss)]
    public void AnActWithNoEncounterOfATierIsReportedOnceNamingTheActAndTier(int act, EncounterTier missing)
    {
        SyntheticContentCatalog catalog = Real();
        catalog.RetainEncounters(encounter => !(encounter.ActNumber == act && encounter.Tier == missing));

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.ActWithoutTier, EncountersSection, $"Act {act} {missing}")],
            Problems(catalog, ContentProblemKind.ActWithoutTier));
    }

    [Fact]
    public void ActFourWithNoEncountersReportsBothEliteAndBossMissing()
    {
        SyntheticContentCatalog catalog = Real();
        catalog.RetainEncounters(static encounter => encounter.ActNumber != 4);

        Assert.Equal(
            [
                new ContentProblem(ContentProblemKind.ActWithoutTier, EncountersSection, "Act 4 Elite"),
                new ContentProblem(ContentProblemKind.ActWithoutTier, EncountersSection, "Act 4 Boss")
            ],
            Problems(catalog, ContentProblemKind.ActWithoutTier));
    }

    [Fact]
    public void ActFourWithEliteAndBossNeedsNoSkirmish()
    {
        SyntheticContentCatalog catalog = Real();
        catalog.RetainEncounters(static encounter => !(encounter.ActNumber == 4 && encounter.Tier == EncounterTier.Skirmish));

        Assert.Empty(Problems(catalog, ContentProblemKind.ActWithoutTier));
    }

    [Fact]
    public void ABossEncounterThatFieldsNoBossClassUnitIsReportedAtTheEncounter()
    {
        SyntheticContentCatalog catalog = Real();
        UnitDefId trooper = catalog.Units.Values.First(static unit => unit.Profile.UnitClass != UnitClass.Boss).Id;
        EncounterDefinition boss = catalog.Encounters.Values.First(static encounter => encounter.IsBoss);
        catalog.Put(boss with { Spawns = [new EnemySpawnSpec(trooper, 4, 2, StartingTier: PromotionTiers.Base)] });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.BossEncounterWithoutBoss, $"{EncountersSection}[{boss.Id.Value}]", boss.Name)],
            Problems(catalog, ContentProblemKind.BossEncounterWithoutBoss));
    }

    [Fact]
    public void ABossEncounterWhoseOnlyBossArrivesAsAReinforcementIsReportedAtTheEncounter()
    {
        SyntheticContentCatalog catalog = Real();
        UnitDefId trooper = catalog.Units.Values.First(static unit => unit.Profile.UnitClass != UnitClass.Boss).Id;
        UnitDefId bossUnit = catalog.Units.Values.First(static unit => unit.Profile.UnitClass == UnitClass.Boss).Id;
        EncounterDefinition boss = catalog.Encounters.Values.First(static encounter => encounter.IsBoss);
        catalog.Put(boss with { Spawns = [new EnemySpawnSpec(trooper, 4, 2, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(bossUnit, 5, 2, SpawnPulse: 2, StartingTier: PromotionTiers.Base)] });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.BossEncounterWithoutBoss, $"{EncountersSection}[{boss.Id.Value}]", boss.Name)],
            Problems(catalog, ContentProblemKind.BossEncounterWithoutBoss));
    }

    [Fact]
    public void ABossEncounterWhoseSpawnIsUnknownRaisesOnlyTheReferenceProblem()
    {
        SyntheticContentCatalog catalog = Real();
        EncounterDefinition boss = catalog.Encounters.Values.First(static encounter => encounter.IsBoss);
        catalog.Put(boss with { Spawns = [new EnemySpawnSpec(new UnitDefId(MissingUnit), 4, 2, StartingTier: PromotionTiers.Base)] });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.DanglingReference, $"{EncountersSection}[{boss.Id.Value}].Spawns[0].UnitDefId", MissingUnit)],
            Problems(catalog, ContentProblemKind.DanglingReference, ContentProblemKind.BossEncounterWithoutBoss));
    }

    [Theory]
    [InlineData(EncounterTier.Skirmish)]
    [InlineData(EncounterTier.Elite)]
    public void ABossClassUnitSpawnedBelowTheBossTierIsReportedAtItsSpawn(EncounterTier tier)
    {
        SyntheticContentCatalog catalog = Real();
        UnitDefId bossUnit = catalog.Units.Values.First(static unit => unit.Profile.UnitClass == UnitClass.Boss).Id;
        EncounterDefinition fight = catalog.Encounters.Values.First(encounter => encounter.Tier == tier);
        catalog.Put(fight with { Spawns = [.. fight.Spawns, new EnemySpawnSpec(bossUnit, 5, 2, SpawnPulse: 2, StartingTier: PromotionTiers.Base)] });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.BossOutsideBossFight, $"{EncountersSection}[{fight.Id.Value}].Spawns[{fight.Spawns.Count}]", bossUnit.Value)],
            Problems(catalog, ContentProblemKind.BossOutsideBossFight));
    }

    [Fact]
    public void TheShippedBossesFightOnlyInBossFights() =>
        Assert.Empty(Problems(Real(), ContentProblemKind.BossOutsideBossFight));

    [Fact]
    public void AnAnomalyWithABlankDescriptionIsReportedAtItsDescription()
    {
        SyntheticContentCatalog catalog = Real();
        AnomalyEventDefinition anomaly = catalog.AnomalyEvents.Values.OrderBy(static e => e.Id.Value, StringComparer.Ordinal).First();
        catalog.Put(anomaly with { Description = " " });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.BlankAnomalyText, $"events.json: AnomalyEvents[{anomaly.Id.Value}].Description", anomaly.Title)],
            Problems(catalog, ContentProblemKind.BlankAnomalyText));
    }

    [Fact]
    public void AChoiceWithABlankResultIsReportedAtItsResult()
    {
        SyntheticContentCatalog catalog = Real();
        AnomalyEventDefinition anomaly = catalog.AnomalyEvents.Values.OrderBy(static e => e.Id.Value, StringComparer.Ordinal).First();
        catalog.Put(anomaly with { Choices = [anomaly.Choices[0], anomaly.Choices[1] with { ResultText = "" }, .. anomaly.Choices.Skip(2)] });

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.BlankAnomalyText, $"events.json: AnomalyEvents[{anomaly.Id.Value}].Choices[1].ResultText", anomaly.Choices[1].Label)],
            Problems(catalog, ContentProblemKind.BlankAnomalyText));
    }

    [Fact]
    public void ShelvesExactlyAtTheirMinimumForEveryFactionRaiseNoProblem()
    {
        Assert.Empty(Problems(Stocked(Real(), static _ => 2, static _ => 2, static _ => 1), ContentProblemKind.ThinShopShelf));
    }

    [Theory]
    [InlineData("chrono", 1, 2, 1, "chrono FactionUnits")]
    [InlineData("chrono", 2, 1, 1, "chrono FactionOrders")]
    [InlineData("ossuary", 2, 2, 0, "ossuary FactionSupport")]
    public void AFactionOneCardShortOnAShelfIsReportedForThatFactionAndShelfOnly(
        string faction, int units, int orders, int support, string reported)
    {
        SyntheticContentCatalog catalog = Stocked(
            Real(),
            f => f == faction ? units : 2,
            f => f == faction ? orders : 2,
            f => f == faction ? support : 1);

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.ThinShopShelf, CommandersSection, reported)],
            Problems(catalog, ContentProblemKind.ThinShopShelf));
    }

    [Fact]
    public void ACardPoolOfOneFactionLeavesTheExoticShelfEmptyAndIsReported()
    {
        SyntheticContentCatalog catalog = Stocked(Real(), static _ => 2, static _ => 2, static _ => 1);
        CommanderDefinition only = catalog.Commanders.Values.OrderBy(static c => c.Id.Value, StringComparer.Ordinal).First();
        catalog.RetainCommanders(commander => commander.Id == only.Id);
        catalog.RetainCards(card => card.IsStarter || card.FactionTag == only.FactionTag);

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.ThinShopShelf, CommandersSection, $"{only.FactionTag} Exotic")],
            Problems(catalog, ContentProblemKind.ThinShopShelf));
    }

    [Fact]
    public void AStarterDeckCardOfAnotherFactionIsReportedAtItsSlot()
    {
        SyntheticContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        CardDefinition foreign = catalog.Cards.Values.First(c => !FactionTags.FitsCommander(c.FactionTag, commander.FactionTag));
        int slot = commander.StartingKit.DeckCardIds.Count;
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, foreign.Id] }
        });

        Assert.Equal(
            [new ContentProblem(
                ContentProblemKind.StarterDeckFactionMismatch,
                $"{CommandersSection}[{commander.Id.Value}].StarterDeckCardIds[{slot}]",
                $"{foreign.Id.Value} ({foreign.FactionTag})")],
            Problems(catalog, ContentProblemKind.StarterDeckFactionMismatch));
    }

    [Fact]
    public void ShippedStarterDecksMatchTheirCommandersFactionOrNeutralAndCarryStarterChassis()
    {
        SyntheticContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        CardDefinition neutralOrder = catalog.Cards.Values.First(c => FactionTags.IsNeutral(c.FactionTag) && c.Play.CardType == CardType.Order && !c.IsStarter);
        CardDefinition upper = catalog.Cards.Values.First(c => c.IsStarter && string.Equals(c.FactionTag, commander.FactionTag, StringComparison.OrdinalIgnoreCase))
            with { Id = new CardDefId("zz_upper_faction_starter"), FactionTag = commander.FactionTag.ToUpperInvariant() };
        catalog.Put(upper);
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, neutralOrder.Id, upper.Id] }
        });

        Assert.Empty(Problems(catalog, ContentProblemKind.StarterDeckFactionMismatch, ContentProblemKind.StarterDeckCardNotStarter));
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    [InlineData(CardType.Augment)]
    public void ANonStarterUnitBannerOrAugmentInAStarterDeckIsReportedAtItsSlot(CardType cardType)
    {
        SyntheticContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        CardDefinition nonStarter = catalog.Cards.Values.First(c =>
            c.Play.CardType == cardType
            && !c.IsStarter
            && FactionTags.FitsCommander(c.FactionTag, commander.FactionTag));
        int slot = commander.StartingKit.DeckCardIds.Count;
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, nonStarter.Id] }
        });

        Assert.Equal(
            [new ContentProblem(
                ContentProblemKind.StarterDeckCardNotStarter,
                $"{CommandersSection}[{commander.Id.Value}].StarterDeckCardIds[{slot}]",
                $"{nonStarter.Id.Value} ({nonStarter.Rarity})")],
            Problems(catalog, ContentProblemKind.StarterDeckCardNotStarter));
    }

    [Fact]
    public void AMissingStarterDeckCardIsNotAlsoReportedAsAFactionOrRarityProblem()
    {
        SyntheticContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        var missing = new CardDefId("zz_missing_starter_card");
        int slot = commander.StartingKit.DeckCardIds.Count;
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, missing] }
        });

        Assert.Equal(
            [new ContentProblem(
                ContentProblemKind.DanglingReference,
                $"{CommandersSection}[{commander.Id.Value}].StarterDeckCardIds[{slot}]",
                missing.Value)],
            Problems(
                catalog,
                ContentProblemKind.DanglingReference,
                ContentProblemKind.StarterDeckFactionMismatch,
                ContentProblemKind.StarterDeckCardNotStarter));
    }

    [Theory]
    [InlineData("Rarity")]
    [InlineData("CardType")]
    public void AStarterCardWithALoaderRejectedRarityOrCardTypeIsNotDoubleReported(string rejectedField)
    {
        SyntheticContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        CardDefinition nonStarterUnit = catalog.Cards.Values.First(c =>
            c.Play.CardType == CardType.Unit
            && !c.IsStarter
            && FactionTags.FitsCommander(c.FactionTag, commander.FactionTag));
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, nonStarterUnit.Id] }
        });
        var loaderProblem = new ContentProblem(
            ContentProblemKind.MissingField,
            $"cards.json: Cards[{nonStarterUnit.Id.Value}].{rejectedField}",
            "");

        ContentProblem[] problems =
        [
            .. ContentValidator.CreateDefault()
                .Validate(new LoadedContent<SyntheticContentCatalog>(catalog, [loaderProblem], TestHelpers.RealSources()))
                .Problems.Where(static problem => problem.Kind == ContentProblemKind.StarterDeckCardNotStarter)
        ];

        Assert.Empty(problems);
    }

    // The real catalog with its non-starter cards replaced by the given number of units, orders and banners of each
    // faction a commander is of, so every shelf's count is the test's to set.
    private static SyntheticContentCatalog Stocked(
        SyntheticContentCatalog catalog, Func<string, int> units, Func<string, int> orders, Func<string, int> support)
    {
        CardDefinition unit = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Unit);
        CardDefinition order = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Order);
        CardDefinition banner = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Banner);
        string[] factions = [.. catalog.Commanders.Values.Select(static c => c.FactionTag).Distinct(StringComparer.OrdinalIgnoreCase)];
        catalog.RetainCards(static card => card.IsStarter);
        foreach (string faction in factions)
        {
            Add(catalog, unit, faction, "unit", units(faction));
            Add(catalog, order, faction, "order", orders(faction));
            Add(catalog, banner, faction, "banner", support(faction));
        }

        return catalog;
    }

    private static void Add(SyntheticContentCatalog catalog, CardDefinition template, string faction, string kind, int count)
    {
        for (int i = 0; i < count; i++)
        {
            catalog.Put(template with { Id = new CardDefId($"zz_{faction}_{kind}_{i}"), FactionTag = faction, Rarity = CardRarity.Common });
        }
    }
}
