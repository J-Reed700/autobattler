using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Plays a battle to the end with a fixed, deliberately simple policy: play every affordable card in hand
/// order onto its first accepted target, then let combat run. It is not meant to play well, only to drive
/// the same commands every time so any behavior change shows up in the recorded hashes.
/// </summary>
internal static class BattleAutopilot
{
    // Battles have no timeout, so stalemates are cut off. Generous enough that real games end on their own.
    private const int MaxTacticalPulses = 40;
    private const int MaxBlitzTicks = BattlePacing.TicksPerSecond * 300;

    // A Tactical pulse ends itself well within this; the budget only bounds a single advance call.
    private const int TacticalAdvanceTicks = BattlePacing.StandardPulseDurationTicks * 10;

    // Blitz decisions are made once per game second, which divides the wave-pulse length evenly.
    private const int BlitzDecisionTicks = BattlePacing.TicksPerSecond;

    // Bounds a decision in case some card can be replayed forever (e.g. a zero-cost card that returns to hand).
    private const int MaxPlaysPerDecision = 30;

    public static BattleRecord Play(BattleSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        var pulseHashes = new Fnv1aHash();

        if (session.GetSnapshot().Flow.Mode == BattleModeKind.TacticalClash)
        {
            PlayTactical(session, pulseHashes);
        }
        else
        {
            PlayBlitz(session, pulseHashes);
        }

        return BattleRecord.Capture(session, pulseHashes.Value);
    }

    private static void PlayTactical(BattleSession session, Fnv1aHash pulseHashes)
    {
        while (IsInProgress(session) && session.GetSnapshot().Flow.Pulse.Number < MaxTacticalPulses)
        {
            PlayAffordableCards(session);
            if (!IsInProgress(session))
            {
                return;
            }

            Require(session.Execute(new StartClashPulseCommand()), "start a clash pulse");
            Require(session.Execute(new AdvanceTicksCommand(TacticalAdvanceTicks)), "advance a clash pulse");
            if (session.GetSnapshot().Flow.Phase == BattlePhase.ClashPulse)
            {
                throw new InvalidOperationException($"A clash pulse outlasted {TacticalAdvanceTicks} ticks.");
            }

            pulseHashes.Add(session.ComputeStateHash());
        }
    }

    private static void PlayBlitz(BattleSession session, Fnv1aHash pulseHashes)
    {
        int pulse = session.GetSnapshot().Flow.Pulse.Number;
        while (IsInProgress(session) && session.GetSnapshot().Flow.CurrentTick < MaxBlitzTicks)
        {
            PlayAffordableCards(session);
            Require(session.Execute(new AdvanceTicksCommand(BlitzDecisionTicks)), "advance realtime ticks");

            int currentPulse = session.GetSnapshot().Flow.Pulse.Number;
            if (currentPulse != pulse)
            {
                pulseHashes.Add(session.ComputeStateHash());
                pulse = currentPulse;
            }
        }
    }

    private static void PlayAffordableCards(BattleSession session)
    {
        for (int play = 0; play < MaxPlaysPerDecision; play++)
        {
            BattleSnapshot snapshot = session.GetSnapshot();
            if (snapshot.Flow.Outcome != BattleOutcome.InProgress || !TryPlayOneCard(session, snapshot))
            {
                return;
            }
        }
    }

    private static bool TryPlayOneCard(BattleSession session, BattleSnapshot snapshot)
    {
        foreach (CardSnapshot card in snapshot.Deck.Hand)
        {
            if (!card.Cost.IsAffordable)
            {
                continue;
            }

            foreach (HexCoord? target in TargetCandidates.For(card, snapshot, session))
            {
                if (session.Execute(new PlayCardCommand(card.InstanceId, target)).Succeeded)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool IsInProgress(BattleSession session) =>
        session.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress;

    private static void Require(CommandResult result, string action)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Autopilot could not {action}: {result.Error}");
        }
    }
}
