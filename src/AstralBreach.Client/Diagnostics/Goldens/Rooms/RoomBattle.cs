using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// Wins the golden run's battle through the battle session's commands, as the smoke test's driver does through the
/// battle screen: each Command Phase plays every card it can, best first, on the first target the battle accepts, then
/// runs the clash pulse to its end. The won battle is completed as GameApp completes it; <see cref="Win"/> then leaves
/// its reward unclaimed, and <see cref="Fight"/> leaves the run where the win took it: the reward open for the golden
/// to claim from, or after an act's boss, the act's transition.
/// </summary>
internal static class RoomBattle
{
    // An act-one fight ends in a handful of pulses; this many means the battle stopped ending.
    private const int MaxCommandPhases = 60;

    // Guards against a hand of free cards that never leave play.
    private const int MaxPlaysPerPhase = 12;

    private const int TicksPerStep = 10;
    private const int MaxStepsPerPulse = 1000;

    /// <summary>Wins the run's battle and leaves its reward unclaimed, which takes the run back to its map.</summary>
    /// <exception cref="InvalidOperationException">The run has no battle, or the battle was lost or would not end.</exception>
    public static void Win(RunSession run, MetaProgression meta)
    {
        Fight(run, meta);
        RoomRequire.Succeeded(run.FinishReward(), "leaving the battle's reward");
    }

    /// <summary>Attempts to win the run's battle and leave its reward unclaimed; returns false on non-victory.</summary>
    public static bool TryWin(RunSession run, MetaProgression meta)
    {
        if (!TryFight(run, meta))
        {
            return false;
        }

        RoomRequire.Succeeded(run.FinishReward(), "leaving the battle's reward");
        return true;
    }

    /// <summary>
    /// Wins the run's battle and completes it, which opens its reward, or after an act's boss, the act's transition.
    /// </summary>
    /// <exception cref="InvalidOperationException">The run has no battle, or the battle was lost or would not end.</exception>
    public static void Fight(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        BattleOutcome outcome = PlayBattle(run);
        if (outcome != BattleOutcome.Victory)
        {
            throw new InvalidOperationException($"The golden run's battle ended in {outcome}.");
        }

        RoomRequire.Succeeded(BattleCompleter.CompleteActiveBattle(run, meta), "completing the won battle");
    }

    /// <summary>Attempts to win and complete the run's battle; returns false when the battle ends in non-victory.</summary>
    public static bool TryFight(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        if (PlayBattle(run) != BattleOutcome.Victory)
        {
            return false;
        }

        RoomRequire.Succeeded(BattleCompleter.CompleteActiveBattle(run, meta), "completing the won battle");
        return true;
    }

    private static BattleOutcome PlayBattle(RunSession run)
    {
        ArgumentNullException.ThrowIfNull(run);
        BattleSession battle = run.ActiveBattle ?? throw new InvalidOperationException("The golden run has no battle to fight.");
        for (int phase = 1; battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress; phase++)
        {
            if (phase > MaxCommandPhases)
            {
                throw new InvalidOperationException($"The battle lasted more than {MaxCommandPhases} Command Phases.");
            }

            PlayHand(battle);
            RunPulse(battle);
        }

        return battle.GetSnapshot().Flow.Outcome;
    }

    private static void PlayHand(BattleSession battle)
    {
        for (int plays = 0; plays < MaxPlaysPerPhase && TryPlayOne(battle); plays++)
        {
        }
    }

    private static bool TryPlayOne(BattleSession battle)
    {
        BattleSnapshot snapshot = battle.GetSnapshot();
        if (snapshot.Flow.Outcome != BattleOutcome.InProgress)
        {
            return false;
        }

        IEnumerable<CardSnapshot> playable = snapshot.Deck.Hand.Where(card => card.Cost.IsAffordable).OrderBy(PlayPriority)
            .ThenByDescending(card => card.Profile.Rarity).ThenByDescending(card => card.Cost.Energy.EffectiveCost);
        return playable.Any(card => TargetCandidates.For(card, snapshot)
            .Any(hex => battle.Execute(new PlayCardCommand(card.InstanceId, hex)).Succeeded));
    }

    /// <summary>Runs one clash pulse of <paramref name="battle"/> to its end, unless the battle is over.</summary>
    public static void RunPulse(BattleSession battle)
    {
        if (battle.GetSnapshot().Flow.Outcome != BattleOutcome.InProgress)
        {
            return;
        }

        if (!battle.Execute(new StartClashPulseCommand()).Succeeded)
        {
            throw new InvalidOperationException("The battle refused to start its clash pulse.");
        }

        for (int step = 0; battle.GetSnapshot().Flow is { Phase: BattlePhase.ClashPulse, Outcome: BattleOutcome.InProgress }; step++)
        {
            if (step > MaxStepsPerPulse)
            {
                throw new InvalidOperationException($"A clash pulse ran more than {MaxStepsPerPulse} steps.");
            }

            battle.Execute(new AdvanceTicksCommand(TicksPerStep));
        }
    }

    // Free orders first (they tend to grant energy, stars or cards), then units, whose bodies carry the clash, then
    // augments for those units, then everything else: the smoke test's order.
    private static int PlayPriority(CardSnapshot card) => card.Profile.CardType switch
    {
        CardType.Order when card.Cost.Energy.EffectiveCost == 0 && !card.Cost.Energy.IsXCost => 0,
        CardType.Unit or CardType.Banner => 1,
        CardType.Augment => 2,
        _ => 3,
    };
}
