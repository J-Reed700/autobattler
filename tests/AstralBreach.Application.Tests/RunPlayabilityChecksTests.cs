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

    private static EditableContentCatalog Real() => EditableContentCatalog.CopyOf(ShippedContent.Catalog);

    private static ContentProblem[] Problems(EditableContentCatalog catalog, params ContentProblemKind[] kinds) =>
        [.. ContentValidator.CreateDefault()
            .Validate(new LoadedContent<EditableContentCatalog>(catalog, [], TestHelpers.RealSources()))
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
        EditableContentCatalog catalog = Real();
        catalog.RetainEncounters(encounter => !(encounter.ActNumber == act && encounter.Tier == missing));

        Assert.Equal(
            [new ContentProblem(ContentProblemKind.ActWithoutTier, EncountersSection, $"Act {act} {missing}")],
            Problems(catalog, ContentProblemKind.ActWithoutTier));
    }

    [Fact]
    public void ActFourWithNoEncountersReportsBothEliteAndBossMissing()
    {
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
        catalog.RetainEncounters(static encounter => !(encounter.ActNumber == 4 && encounter.Tier == EncounterTier.Skirmish));

        Assert.Empty(Problems(catalog, ContentProblemKind.ActWithoutTier));
    }

    [Fact]
    public void ABossEncounterThatFieldsNoBossClassUnitIsReportedAtTheEncounter()
    {
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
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
    public void ShelvesExactlyAtTheirMinimumForEveryFactionRaiseNoProblem()
    {
        Assert.Empty(Problems(Stocked(Real(), static _ => 2, static _ => 2, static _ => 1), ContentProblemKind.ThinShopShelf));
    }

    [Theory]
    [InlineData(FactionTag.Chrono, 1, 2, 1, "Chrono FactionUnits")]
    [InlineData(FactionTag.Chrono, 2, 1, 1, "Chrono FactionOrders")]
    [InlineData(FactionTag.Ossuary, 2, 2, 0, "Ossuary FactionSupport")]
    public void AFactionOneCardShortOnAShelfIsReportedForThatFactionAndShelfOnly(
        FactionTag faction, int units, int orders, int support, string reported)
    {
        EditableContentCatalog catalog = Stocked(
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
        EditableContentCatalog catalog = Stocked(Real(), static _ => 2, static _ => 2, static _ => 1);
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
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
        CommanderDefinition commander = catalog.Commanders.Values.First();
        CardDefinition neutralOrder = catalog.Cards.Values.First(c => FactionTags.IsNeutral(c.FactionTag) && c.Play.CardType == CardType.Order && !c.IsStarter);
        CardDefinition factionStarter = catalog.Cards.Values.First(c => c.IsStarter && c.FactionTag == commander.FactionTag)
            with { Id = new CardDefId("zz_faction_starter") };
        catalog.Put(factionStarter);
        catalog.Put(commander with
        {
            StartingKit = commander.StartingKit with { DeckCardIds = [.. commander.StartingKit.DeckCardIds, neutralOrder.Id, factionStarter.Id] }
        });

        Assert.Empty(Problems(catalog, ContentProblemKind.StarterDeckFactionMismatch, ContentProblemKind.StarterDeckCardNotStarter));
    }

    [Theory]
    [InlineData(CardType.Unit)]
    [InlineData(CardType.Banner)]
    [InlineData(CardType.Augment)]
    public void ANonStarterUnitBannerOrAugmentInAStarterDeckIsReportedAtItsSlot(CardType cardType)
    {
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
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
        EditableContentCatalog catalog = Real();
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
                .Validate(new LoadedContent<EditableContentCatalog>(catalog, [loaderProblem], TestHelpers.RealSources()))
                .Problems.Where(static problem => problem.Kind == ContentProblemKind.StarterDeckCardNotStarter)
        ];

        Assert.Empty(problems);
    }

    // The real catalog with its non-starter cards replaced by the given number of units, orders and banners of each
    // faction a commander is of, so every shelf's count is the test's to set.
    private static EditableContentCatalog Stocked(
        EditableContentCatalog catalog, Func<FactionTag, int> units, Func<FactionTag, int> orders, Func<FactionTag, int> support)
    {
        CardDefinition unit = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Unit);
        CardDefinition order = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Order);
        CardDefinition banner = catalog.Cards.Values.First(static card => !card.IsStarter && card.Play.CardType == CardType.Banner);
        FactionTag[] factions = [.. catalog.Commanders.Values.Select(static c => c.FactionTag).Distinct()];
        catalog.RetainCards(static card => card.IsStarter);
        foreach (FactionTag faction in factions)
        {
            Add(catalog, unit, faction, "unit", units(faction));
            Add(catalog, order, faction, "order", orders(faction));
            Add(catalog, banner, faction, "banner", support(faction));
        }

        return catalog;
    }

    private static void Add(EditableContentCatalog catalog, CardDefinition template, FactionTag faction, string kind, int count)
    {
        for (int i = 0; i < count; i++)
        {
            catalog.Put(template with { Id = new CardDefId($"zz_{faction}_{kind}_{i}"), FactionTag = faction, Rarity = CardRarity.Common });
        }
    }
}
