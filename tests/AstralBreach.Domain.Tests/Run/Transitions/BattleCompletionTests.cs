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
    public void AnActThreeBossVictoryOpensTheBreachThresholdWithExtractionAllowed()
    {
        // Act 3 Boss opens the Breach Threshold transition (CanExtract = true -> Standard Victory, or descend to Act 4).
        RunAggregate act3WinRun = StartOnABoss(actNumber: 3, seed: 14UL);

        Assert.Equal(RunOperationError.None, act3WinRun.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunPhase.ActTransition, act3WinRun.Phase);
        Assert.NotNull(act3WinRun.PendingActTransition);
        Assert.Equal(3, act3WinRun.PendingActTransition!.CompletedActNumber);
        Assert.Equal(4, act3WinRun.PendingActTransition.NextActNumber);
        Assert.True(act3WinRun.PendingActTransition.CanExtract);
        Assert.Equal(110, act3WinRun.MaxHp);
        Assert.Equal(95, act3WinRun.CurrentHp);
        Assert.Equal(80 + BattleSalvage.ForBoss(3), act3WinRun.Salvage);
        Assert.Equal(1, act3WinRun.BattlesWon);

        CosmeticDefId? trophy = act3WinRun.PendingActTransition.CosmeticReward;
        Assert.Equal(RunOperationError.None, act3WinRun.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.Victory, act3WinRun.Phase);
        Assert.Null(act3WinRun.PendingActTransition);
        Assert.Equal(RunVictoryTier.Standard, act3WinRun.VictoryTier);
        Assert.Equal(trophy, act3WinRun.VictoryCosmeticReward);
    }

    [Fact]
    public void AnActFourBossVictoryOpensTheVoidPortalWithMythicExtractionAllowed()
    {
        RunAggregate act4WinRun = StartOnABoss(actNumber: 4, seed: 15UL);

        Assert.Equal(RunOperationError.None, act4WinRun.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunPhase.ActTransition, act4WinRun.Phase);
        Assert.NotNull(act4WinRun.PendingActTransition);
        Assert.Equal(4, act4WinRun.PendingActTransition!.CompletedActNumber);
        Assert.Equal(5, act4WinRun.PendingActTransition.NextActNumber);
        Assert.Equal(ActTransitionKind.VoidPortal, act4WinRun.PendingActTransition.Kind);
        Assert.True(act4WinRun.PendingActTransition.CanExtract);
        Assert.Equal(80 + BattleSalvage.ForBoss(4), act4WinRun.Salvage);

        Assert.Equal(RunOperationError.None, act4WinRun.ExtractFromBreachThreshold());
        Assert.Equal(RunPhase.Victory, act4WinRun.Phase);
        Assert.Equal(RunVictoryTier.Mythic, act4WinRun.VictoryTier);
    }

    [Fact]
    public void AnActFiveBossVictoryWinsTheVoidDimensionDirectly()
    {
        RunAggregate act5WinRun = StartOnABoss(actNumber: 5, seed: 16UL);

        Assert.Equal(RunOperationError.None, act5WinRun.CompleteBattle(BattleOutcome.Victory, 40, NoCosmetics));
        Assert.Equal(RunPhase.Victory, act5WinRun.Phase);
        Assert.Null(act5WinRun.PendingActTransition);
        Assert.Equal(RunVictoryTier.VoidAscendant, act5WinRun.VictoryTier);
        Assert.Equal(40, act5WinRun.CurrentHp);
        Assert.Equal(80 + BattleSalvage.ForBoss(5), act5WinRun.Salvage);
        Assert.Equal(1, act5WinRun.BattlesWon);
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
