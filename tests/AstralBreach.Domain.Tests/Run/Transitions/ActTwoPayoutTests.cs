using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>What Act 2's skirmish and boss pay, heal and open, once the campaign has advanced to it.</summary>
public sealed class ActTwoPayoutTests
{
    private readonly RunAggregate _run = CampaignRun.StartInActTwo();
    private readonly int _salvageBeforeAct2;

    public ActTwoPayoutTests()
    {
        _salvageBeforeAct2 = _run.Salvage;
    }

    [Fact]
    public void AnActTwoSkirmishPaysTheScaledSkirmishSalvage()
    {
        // Act 2 Skirmish (+53 salvage).
        Assert.Equal(RunOperationError.None, _run.SelectNode(new MapNodeId(1)));
        Assert.Equal(RunOperationError.None, _run.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));

        Assert.Equal(_salvageBeforeAct2 + BattleSalvage.SkirmishReward + 18, _run.Salvage);
    }

    [Fact]
    public void AnActTwoBossVictoryOpensTheTransitionToActThreeWithTheScaledHealing()
    {
        // Boss (+165 salvage, +10 MaxHp -> 120, heal >= 60).
        CampaignRun.PlayActTwoThroughTheBoss(_run);

        Assert.Equal(RunPhase.ActTransition, _run.Phase);
        Assert.Equal(120, _run.MaxHp);
        Assert.Equal(100, _run.CurrentHp); // 40 + 50% of 120 (60) = 100
        Assert.Equal(2, _run.PendingActTransition!.CompletedActNumber);
        Assert.Equal(3, _run.PendingActTransition.NextActNumber);
    }

    [Fact]
    public void AnActTwoSkirmishAndBossPayTheirScaledSalvage()
    {
        CampaignRun.PlayActTwoThroughTheBoss(_run);

        Assert.Equal(_salvageBeforeAct2 + (BattleSalvage.SkirmishReward + 18) + (BattleSalvage.BossReward + 45), _run.Salvage);
    }
}
