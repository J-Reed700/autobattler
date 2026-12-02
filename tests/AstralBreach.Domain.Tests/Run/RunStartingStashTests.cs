using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run;

public sealed class RunStartingStashTests
{
    private static readonly IReadOnlyList<ItemDefinition> ItemPool =
    [
        new ItemDefinition(new ItemDefId("item_rare"), "Aegis Matrix", "Bonus shield", ItemRarity.Rare, StartingShield: 15),
        new ItemDefinition(new ItemDefId("item_common_b"), "Arc Core", "Bonus attack", ItemRarity.Common, BonusAttack: 4),
        new ItemDefinition(new ItemDefId("item_common_a"), "Flux Cell", "Bonus flux", ItemRarity.Common, BonusFlux: 3),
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
            commanderUnitId,
            "Kael",
            "Breach Captain",
            "vanguard",
            "Test commander.",
            new RelicDefId("relic_starter"),
            [new CardDefId("card_unit_trooper")]);
        var commanderUnit = new UnitDefinition(
            commanderUnitId,
            "Kael",
            UnitClass.Commander,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            new UnitStats(100, 12, 10, 1.0, 2, 100, 10.0, 0.0, 1.5, 0.0, 1, 12),
            Reforming: false, InnateTriggers: []);
        var starterCard = new CardDefinition(
            commander.StarterDeckCardIds[0], "Trooper", "Unit", CardType.Unit, 1, CardTargetRule.DeployOrPromoteHex, Rarity: CardRarity.Starter, FactionTag: FactionTags.Neutral);
        var startingRelic = new RelicDefinition(commander.StartingRelicId, "Starter Core", "Starter", Rarity: RelicRarity.Starter, FactionTag: FactionTags.Neutral);
        var node = new MapNode(new MapNodeId(1), 0, 0, MapNodeType.ForgeCamp, null, null, []);
        var map = new ActMap(1, 1, 1, [node], node.Id);
        TestContent content = TestContent.ForRun(commander, commanderUnit, [starterCard], [startingRelic], map) with
        {
            Items = itemPool.ToDictionary(static item => item.Id)
        };
        return TestRuns.Start(commander, map, seed, content);
    }
}
