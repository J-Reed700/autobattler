using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// A seeded battle fed to the log the way BattleScreen feeds it: the log reset as the battle opens, then after each
/// card played and each frame of a clash pulse, the battle's new events recorded with its snapshot whenever there are
/// any. A pulse is written in full as it starts and ends and hashed every frame between.
/// </summary>
internal sealed class CombatLogFight
{
    // Faster than BattleScreen's clock pays ticks out at normal speed, as in the board golden, but still a refresh
    // every couple of ticks, so the log sees the events in the small batches the game shows them in.
    private const int TicksPerFrame = 2;

    // Each seeded battle is over within four pulses; more means the scenario lost its way.
    private const int MaxPulses = 6;
    private const int MaxStepsPerPulse = 400;

    private readonly CombatLogStage _stage;
    private readonly WidgetBattle _battle;
    private readonly string _name;

    public CombatLogFight(CombatLogStage stage, WidgetBattle battle, string name)
    {
        _stage = stage;
        _battle = battle;
        _name = name;
    }

    public BattleSnapshot Snapshot => _battle.Snapshot;

    /// <summary>The log reset for the battle, after the events of its setting up are drained, as BattleScreen opens it.</summary>
    public IEnumerable<GoldenCue> Opened()
    {
        _ = _battle.Session.DrainVisualEvents();
        _stage.Log.ResetForBattle(_stage.Catalog, _battle.Snapshot);
        yield return GoldenCue.Checkpoint($"{_name}: the log reset as the battle opens");
    }

    /// <summary>The battle's next <paramref name="pulses"/> pulses, or fewer when it ends first.</summary>
    public IEnumerable<GoldenCue> Pulses(int pulses, bool playingCards)
    {
        for (int i = 0; i < pulses && _battle.Snapshot.Flow.Outcome == BattleOutcome.InProgress; i++)
        {
            int pulse = _battle.Snapshot.Flow.Pulse.Number + 1;
            if (pulse > MaxPulses)
            {
                throw new InvalidOperationException($"{_name} lasted more than {MaxPulses} pulses.");
            }

            foreach (GoldenCue cue in (playingCards ? PlayedHand(pulse) : []).Concat(Pulse(pulse)))
            {
                yield return cue;
            }
        }
    }

    /// <summary>The battle's pulses until it is won or lost.</summary>
    public IEnumerable<GoldenCue> ToTheEnd(bool playingCards) => Pulses(MaxPulses, playingCards);

    // Every card the player can pay for, played where the board golden plays it, each play refreshing the log.
    private IEnumerable<GoldenCue> PlayedHand(int pulse)
    {
        foreach (CardInstanceId instance in _battle.Hand.Select(c => c.InstanceId).ToList())
        {
            BattleSnapshot snapshot = _battle.Snapshot;
            CardSnapshot? card = snapshot.Deck.Hand.FirstOrDefault(c => c.InstanceId == instance);
            if (card is { Cost.IsAffordable: true } && BoardTargets.For(_battle.Session, snapshot, card) is { } hex)
            {
                Played(card, hex);
                yield return GoldenCue.Wait(1);
            }
        }

        yield return GoldenCue.Checkpoint($"{_name}: the hand played before pulse {pulse}");
    }

    // A card that takes no target is played untargeted, as BattleScreen plays it from a click anywhere on the board.
    private void Played(CardSnapshot card, HexCoord hex)
    {
        HexCoord? target = card.Profile.TargetRule == CardTargetRule.None ? null : hex;
        CommandResult result = _battle.Session.Execute(new PlayCardCommand(card.InstanceId, target));
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"{_name} refused to play {card.DefId.Value}: {result.Error}.");
        }

        Refresh();
    }

    private IEnumerable<GoldenCue> Pulse(int pulse)
    {
        _battle.Session.Execute(new StartClashPulseCommand());
        Refresh();
        yield return GoldenCue.Checkpoint($"{_name}: pulse {pulse} started");
        int step = 0;
        while (_battle.Snapshot.Flow is { Phase: BattlePhase.ClashPulse, Outcome: BattleOutcome.InProgress })
        {
            if (++step > MaxStepsPerPulse)
            {
                throw new InvalidOperationException($"{_name}'s pulse {pulse} ran more than {MaxStepsPerPulse} steps.");
            }

            _battle.Session.Execute(new AdvanceTicksCommand(TicksPerFrame));
            Refresh();
            yield return GoldenCue.Wait(1);
        }

        yield return GoldenCue.Checkpoint($"{_name}: pulse {pulse} over after {step} steps, {_battle.Snapshot.Flow.Outcome}");
    }

    // What a refresh of BattleScreen does for the log: the snapshot, then the events drained since the last refresh.
    private void Refresh()
    {
        BattleSnapshot snapshot = _battle.Snapshot;
        IReadOnlyList<IDomainEvent> events = _battle.Session.DrainVisualEvents();
        if (events.Count > 0)
        {
            _stage.Log.RecordEvents(snapshot, events);
        }
    }
}
