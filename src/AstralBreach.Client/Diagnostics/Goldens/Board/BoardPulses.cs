using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// The battle fought to its end: each clash pulse run a few ticks and a refresh a frame, the way BattleScreen runs one,
/// and between pulses every card the player can afford played by click.
/// </summary>
internal sealed class BoardPulses
{
    // Faster than BattleScreen's clock pays ticks out at normal speed, so the battle ends in a few hundred frames, but
    // still a refresh every couple of ticks, so the board sees the events in the small batches the game shows them in.
    private const int TicksPerFrame = 2;

    // The seeded battle is won in four pulses; more means the scenario lost its way.
    private const int MaxPulses = 8;
    private const int MaxStepsPerPulse = 400;

    private readonly BoardStage _stage;
    private readonly BoardPlays _plays;
    private readonly HashSet<CardDefId> _playedInFull = [];

    public BoardPulses(BoardStage stage)
    {
        _stage = stage;
        _plays = new BoardPlays(stage);
    }

    public IEnumerable<GoldenCue> Play()
    {
        for (int pulse = 1; _stage.Snapshot.Flow.Outcome == BattleOutcome.InProgress; pulse++)
        {
            if (pulse > MaxPulses)
            {
                throw new InvalidOperationException($"The battle lasted more than {MaxPulses} pulses.");
            }

            foreach (GoldenCue cue in PlayHand().Concat(Pulse(pulse)))
            {
                yield return cue;
            }
        }

        foreach (GoldenCue cue in BoardWatch.UntilEffectsEnd($"the battle ended in {_stage.Snapshot.Flow.Outcome}", _stage.Board))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> PlayHand()
    {
        foreach (CardInstanceId instance in _stage.Snapshot.Deck.Hand.Select(c => c.InstanceId).ToList())
        {
            // Each play spends Energy and can move other cards, so every card is looked at as the hand is now.
            BattleSnapshot snapshot = _stage.Snapshot;
            CardSnapshot? card = snapshot.Deck.Hand.FirstOrDefault(c => c.InstanceId == instance);
            if (card is { Cost.IsAffordable: true } && BoardTargets.For(_stage.Session, snapshot, card) is { } hex)
            {
                // Only a card's first play is written in full; the hashes still compare every later one.
                IEnumerable<GoldenCue> play = _playedInFull.Add(card.DefId) ? _plays.Played(card, hex) : _plays.Hashed(card, hex);
                foreach (GoldenCue cue in play)
                {
                    yield return cue;
                }
            }
        }
    }

    private IEnumerable<GoldenCue> Pulse(int pulse)
    {
        _stage.StartPulse();
        yield return GoldenCue.Checkpoint($"pulse {pulse} started");
        int step = 0;
        while (_stage.Snapshot.Flow is { Phase: BattlePhase.ClashPulse, Outcome: BattleOutcome.InProgress })
        {
            if (++step > MaxStepsPerPulse)
            {
                throw new InvalidOperationException($"Pulse {pulse} ran more than {MaxStepsPerPulse} steps.");
            }

            // Written in full as it starts and ends, a pulse is hashed every frame between.
            _stage.AdvanceTicks(TicksPerFrame);
            yield return GoldenCue.Wait(1);
        }

        yield return GoldenCue.Checkpoint($"pulse {pulse} over after {step} steps, {_stage.Snapshot.Flow.Phase}");
    }
}
