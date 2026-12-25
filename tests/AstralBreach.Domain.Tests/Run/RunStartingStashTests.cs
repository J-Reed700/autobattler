using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class RunStartingStashTests
{
    private static readonly IReadOnlyList<ItemDefinition> ItemPool =
    [
        new ItemDefinition(new ItemDefId("item_rare"), "Aegis Matrix", "Bonus shield", ItemRarity.Rare, Opening: new LoadoutOpening(StartingShield: 15)),
        new ItemDefinition(new ItemDefId("item_common_b"), "Arc Core", "Bonus attack", ItemRarity.Common, new StatModifier { Attack = 4 }),
        new ItemDefinition(new ItemDefId("item_common_a"), "Flux Cell", "Bonus flux", ItemRarity.Common, new StatModifier { Flux = 3 }),
    ];

    [Fact]
    public void StartNewStashesOneCommonItemThatDependsOnlyOnTheSeed()
    {
        RunAggregate run = StartRun(seed: 7UL, ItemPool);
        RunAggregate sameSeedReorderedPool = StartRun(seed: 7UL, [.. ItemPool.Reverse()]);

        ItemDefId stashed = Assert.Single(run.ItemStash);
        Assert.Equal(ItemRarity.Common, ItemPool.Single(i => i.Id == stashed).Rarity);
        Assert.Equal(run.ItemStash, sameSeedReorderedPool.ItemStash);
    }

    [Fact]
    public void StartNewLeavesTheStashEmptyWhenThePoolHasNoCommonItem()
    {
        RunAggregate run = StartRun(seed: 7UL, [.. ItemPool.Where(i => i.Rarity != ItemRarity.Common)]);

        Assert.Empty(run.ItemStash);
    }

    private static RunAggregate StartRun(ulong seed, IReadOnlyList<ItemDefinition> itemPool)
    {
        var commanderUnitId = new UnitDefId("unit_cmd_test");
        var commander = new CommanderDefinition(
            new CommanderDefId("cmd_test"),
            0,
            commanderUnitId,
            "Kael",
            FactionTag.Aegis,
            new CommanderBlurb("Breach Captain", "Test commander."),
            new StartingKit(new RelicDefId("relic_starter"), [new CardDefId("card_unit_trooper")]));
        var commanderUnit = new UnitDefinition(
            commanderUnitId,
            "Kael",
            new UnitProfile(UnitClass.Commander, MovementArchetype.Vanguard, TargetingPriority.Nearest, Traits: [], Footprint: UnitFootprint.Single),
            new UnitStats(100, new UnitOffense(12, 10, 1.0, 0.0, 1.5), 2, new UnitMana(100, 10.0), 0.0, 1, 12),
            Reforming: false,
            new UnitKit(InnateTriggers: []));
        var starterCard = new CardDefinition(
            commander.StartingKit.DeckCardIds[0],
            "Trooper",
            "Unit",
            FactionTag.Neutral,
            new CardCost(1),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex),
            Rarity: CardRarity.Starter);
        var startingRelic = new RelicDefinition(commander.StartingKit.RelicId, "Starter Core", "Starter", Rarity: RelicRarity.Starter, FactionTag: FactionTag.Neutral);
        var node = new MapNode(new MapNodeId(1), new MapNodePlacement(0, 0), MapNodeType.ForgeCamp, null, null, []);
        var map = new ActMap(1, 1, 1, [node], node.Id);
        TestContent content = TestContent.ForRun(commander, commanderUnit, [starterCard], [startingRelic], map) with
        {
            Items = itemPool.ToDictionary(static item => item.Id)
        };
        return TestRuns.Start(commander, map, seed, content);
    }
}
