using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rewards;

/// <summary>The two major spoils a plain elite offers, a relic and a gear item, of which a run may claim only one.</summary>
public sealed class MajorSpoilsTests
{
    private readonly RunAggregate _run = StartAndWinAnElite();

    [Fact]
    public void AnEliteOffersBothARelicAndAGear()
    {
        Assert.NotNull(_run.PendingReward?.MajorSpoils.Relic);
        Assert.NotNull(_run.PendingReward?.MajorSpoils.Item);
    }

    [Fact]
    public void ClaimingTheRelicLocksOutTheGear()
    {
        // Choosing Relic locks out Gear
        Assert.Equal(RunOperationError.None, _run.ClaimRewardRelic());

        Assert.Equal(RunOperationError.MajorSpoilAlreadyChosen, _run.ClaimRewardItem());
        Assert.Empty(_run.ItemStash);
    }

    [Fact]
    public void ClaimingTheGearLocksOutTheRelic()
    {
        // Choosing Gear locks out Relic
        int relicsBefore = _run.Relics.Count;

        Assert.Equal(RunOperationError.None, _run.ClaimRewardItem());

        Assert.Equal(RunOperationError.MajorSpoilAlreadyChosen, _run.ClaimRewardRelic());
        Assert.Single(_run.ItemStash);
        Assert.Equal(relicsBefore, _run.Relics.Count);
    }

    private static RunAggregate StartAndWinAnElite()
    {
        var item = new ItemDefinition(new ItemDefId("item_test_core"), "Aegis Core", "Grants +10 Max HP.", ItemRarity.Rare, new StatModifier { MaxHp = 10 });
        var items = new Dictionary<ItemDefId, ItemDefinition> { [item.Id] = item };
        ActMap map = TestMaps.Linear(1, (MapNodeType.Elite, new EncounterDefId("enc_elite_1"), null));
        CommanderDefinition commander = VanguardWorld.Commander();
        RunAggregate run = Start(commander, map, 42UL, VanguardWorld.Content(commander, map, maxHp: 80) with { Items = items });
        Assert.Equal(RunOperationError.None, run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, run.CompleteBattle(BattleOutcome.Victory, 70, NoCosmetics));
        return run;
    }
}
