using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Resting at a forge camp: the commander heals a share of Max HP, never above it.</summary>
public sealed class ForgeCampRestTests
{
    private readonly RunAggregate _run;

    public ForgeCampRestTests()
    {
        ActMap map = TestMaps.Linear(
            (MapNodeType.Skirmish, new EncounterDefId("enc_1"), null),
            (MapNodeType.ForgeCamp, null, null),
            (MapNodeType.ForgeCamp, null, null));
        _run = ForgeCampRun.Start(map, 99UL);

        // Take damage in Skirmish first: 100 -> 50 HP.
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 50, NoCosmetics));
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
    }

    [Fact]
    public void RestHealsThirtyPercentOfMaxHpAndLeavesTheForge()
    {
        // Forge 1: Rest heals 30% of 100 (= 30) -> 80 HP.
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));

        Assert.Equal(RunOperationError.None, _run.UseForgeRest());
        Assert.Equal(80, _run.CurrentHp);
        Assert.Equal(RunPhase.MapNavigation, _run.Phase);
    }

    [Fact]
    public void RestHealingIsClampedToMaxHp()
    {
        // Forge 2: Rest heals 30% of 100 (= 30), clamped to MaxHp (100).
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, _run.UseForgeRest());
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(3)));

        Assert.Equal(RunOperationError.None, _run.UseForgeRest());
        Assert.Equal(100, _run.CurrentHp);
    }
}
