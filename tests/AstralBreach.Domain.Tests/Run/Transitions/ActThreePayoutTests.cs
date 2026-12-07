using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>What Act 3's elite and boss pay, and the victory its boss wins the campaign.</summary>
public sealed class ActThreePayoutTests
{
    private readonly RunAggregate _run = CampaignRun.StartInActThree();
    private readonly int _salvageBeforeAct3;

    public ActThreePayoutTests()
    {
        _salvageBeforeAct3 = _run.Salvage;
    }

    [Fact]
    public void AnActThreeEliteKillPaysTheScaledEliteSalvage()
    {
        // Act 3 Elite (+120).
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));

        Assert.Equal(_salvageBeforeAct3 + BattleSalvage.EliteReward + 50, _run.Salvage);
    }

    [Fact]
    public void AnActThreeBossVictoryOpensTheBreachThresholdAndAllowsExtractionToVictory()
    {
        PlayEliteThroughTheBoss();

        Assert.Equal(RunPhase.ActTransition, _run.Phase);
        Assert.NotNull(_run.PendingActTransition);
        Assert.Equal(3, _run.PendingActTransition!.CompletedActNumber);
        Assert.Equal(4, _run.PendingActTransition.NextActNumber);
        Assert.True(_run.PendingActTransition.CanExtract);

        Assert.Equal(RunOperationError.None, _run.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.Victory, _run.Phase);
        Assert.Null(_run.PendingActTransition);
        Assert.Equal(RunVictoryTier.Standard, _run.VictoryTier);
    }

    [Fact]
    public void AnActThreeEliteAndBossPayTheirScaledSalvage()
    {
        // Boss (+210 -> Victory).
        PlayEliteThroughTheBoss();

        Assert.Equal(_salvageBeforeAct3 + (BattleSalvage.EliteReward + 50) + (BattleSalvage.BossReward + 90), _run.Salvage);
    }

    private void PlayEliteThroughTheBoss()
    {
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 90, NoCosmetics));
        Assert.Equal(RunOperationError.None, _run.FinishRewardAndReturnToMap());
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(2)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 75, NoCosmetics));
    }
}
