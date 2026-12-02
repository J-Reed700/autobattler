using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using static AstralBreach.Domain.Tests.Run.TestRuns;

namespace AstralBreach.Domain.Tests.Run.Transitions;

/// <summary>What a run becomes when the battle at its current node ends: an act transition, the campaign victory, or defeat.</summary>
public sealed class BattleCompletionTests
{
    private static readonly MapNodeId OnlyNode = new(1);

    private readonly CommanderDefinition _commander = VanguardWorld.Commander();

    [Fact]
    public void ABattleStillInProgressCannotBeCompleted()
    {
        RunAggregate run = StartOnASkirmish(12UL);

        Assert.Equal(RunOperationError.BattleStillInProgress, run.CompleteBattle(BattleOutcome.InProgress, 90, NoCosmetics));
        Assert.Equal(RunPhase.InBattle, run.Phase);
    }

    [Fact]
    public void AnActOneBossVictoryOpensTheTransitionToActTwo()
    {
        // Act 1 Boss transitions to ActTransition (not immediate campaign Victory).
        RunAggregate act1WinRun = StartOnABoss(actNumber: 1, seed: 11UL);

        Assert.Equal(RunOperationError.None, act1WinRun.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunPhase.ActTransition, act1WinRun.Phase);
        Assert.NotNull(act1WinRun.PendingActTransition);
        Assert.Equal(1, act1WinRun.PendingActTransition!.CompletedActNumber);
        Assert.Equal(2, act1WinRun.PendingActTransition.NextActNumber);
        Assert.Equal(110, act1WinRun.MaxHp);
        Assert.Equal(95, act1WinRun.CurrentHp); // 40 + 50% of 110 (55) = 95
        Assert.Equal(80 + BattleSalvage.BossReward, act1WinRun.Salvage);
        Assert.Equal(1, act1WinRun.BattlesWon);
    }

    [Fact]
    public void AnActThreeBossVictoryWinsTheCampaignWithActThreeScaledSalvage()
    {
        // Act 3 Boss transitions to campaign Victory with Act 3 scaled salvage (+80).
        RunAggregate act3WinRun = StartOnABoss(actNumber: 3, seed: 14UL);

        Assert.Equal(RunOperationError.None, act3WinRun.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunPhase.Victory, act3WinRun.Phase);
        Assert.Null(act3WinRun.PendingActTransition);
        Assert.Equal(40, act3WinRun.CurrentHp);
        Assert.Equal(80 + BattleSalvage.BossReward + 90, act3WinRun.Salvage);
        Assert.Equal(1, act3WinRun.BattlesWon);
    }

    [Fact]
    public void ADefeatOutcomeEndsTheRunWithZeroHpEvenWithHpRemaining()
    {
        // Explicit Defeat outcome even with positive remaining HP parameter.
        RunAggregate defeatRun = StartOnASkirmish(12UL);

        Assert.Equal(RunOperationError.None, defeatRun.CompleteBattle(BattleOutcome.Defeat, 25, NoCosmetics));
        Assert.Equal(RunPhase.Defeat, defeatRun.Phase);
        Assert.Equal(0, defeatRun.CurrentHp);
    }

    [Fact]
    public void ZeroHpEndsTheRunEvenWhenTheOutcomeIsVictory()
    {
        // 0 HP triggers Defeat even if outcome argument says Victory.
        RunAggregate zeroHpRun = StartOnASkirmish(13UL);

        Assert.Equal(RunOperationError.None, zeroHpRun.CompleteBattle(BattleOutcome.Victory, 0, NoCosmetics));
        Assert.Equal(RunPhase.Defeat, zeroHpRun.Phase);
        Assert.Equal(0, zeroHpRun.CurrentHp);
    }

    /// <summary>A real-time run on the boss alone of an act map, with its battle entered.</summary>
    private RunAggregate StartOnABoss(int actNumber, ulong seed)
    {
        ActMap map = TestMaps.Linear(actNumber, (MapNodeType.Boss, new EncounterDefId($"enc_boss_{actNumber}"), null));
        RunAggregate run = RunAggregate.StartNew(
            _commander, BattleModeKind.RealtimeBlitz, seed, breachDepth: 0, map, VanguardWorld.Content(_commander, map), TestRuns.Stamp);
        Assert.Equal(RunOperationError.None, run.SelectNode(OnlyNode));
        return run;
    }

    /// <summary>A run on a map of one skirmish, with its battle entered.</summary>
    private RunAggregate StartOnASkirmish(ulong seed)
    {
        ActMap map = TestMaps.Linear((MapNodeType.Skirmish, new EncounterDefId("enc_1"), null));
        RunAggregate run = Start(_commander, map, seed, VanguardWorld.Content(_commander, map));
        Assert.Equal(RunOperationError.None, run.SelectNode(OnlyNode));
        return run;
    }
}
