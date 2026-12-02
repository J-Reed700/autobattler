using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Board;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// Plays a command phase through the screen's own controls by the run autopilot's greedy rule: the dearest card it
/// can afford first, on the first hex its rule allows, a refused card set aside until another plays, until none
/// plays; then it starts the clash and watches the pulse out.
/// </summary>
internal sealed class GreedyHand
{
    private const int MostPlays = 12;

    private readonly BattleStage _stage;

    public GreedyHand(BattleStage stage)
    {
        _stage = stage;
    }

    /// <summary>Command phases played and pulses watched until the battle is decided.</summary>
    public IEnumerable<GoldenCue> PlayOut(string label)
    {
        while (_stage.Run.ActiveBattle?.GetSnapshot() is { Flow.Outcome: BattleOutcome.InProgress } snapshot)
        {
            foreach (GoldenCue cue in PlayPulse($"{label}, command phase {snapshot.Flow.Pulse.Number + 1}"))
            {
                yield return cue;
            }
        }
    }

    /// <summary>One command phase played, the clash started, and the pulse watched to its end.</summary>
    public IEnumerable<GoldenCue> PlayPulse(string label) => RoomSteps.InOrder(
        () => PlayHand(label),
        () => _stage.Input.Click(_stage.Input.Button("START CLASH"), $"{label}: clash started"),
        () => BattleWatch.Pulse(_stage, $"{label}: pulse over"));

    /// <summary>The hand played by the greedy rule, as far as it plays.</summary>
    public IEnumerable<GoldenCue> PlayHand(string label)
    {
        var refused = new HashSet<CardInstanceId>();
        for (int plays = 0; plays < MostPlays && Next(refused) is { } play;)
        {
            foreach (GoldenCue cue in Cast(play.Card, play.Hex, label))
            {
                yield return cue;
            }

            if (_stage.Snapshot.Deck.Hand.Any(card => card.InstanceId == play.Card.InstanceId))
            {
                refused.Add(play.Card.InstanceId);
                foreach (GoldenCue cue in _stage.Input.Key(Key.Escape, $"{label}: {play.Card.Profile.Name} refused, set aside"))
                {
                    yield return cue;
                }

                continue;
            }

            refused.Clear();
            plays++;
        }
    }

    private IEnumerable<GoldenCue> Cast(CardSnapshot card, HexCoord hex, string label) => RoomSteps.InOrder(
        () => _stage.Input.Click(_stage.Input.Card(card), $"{label}: {card.Profile.Name} selected"),
        () => _stage.Input.ClickHex(hex, $"{label}: {card.Profile.Name} played at {hex}"));

    private (CardSnapshot Card, HexCoord Hex)? Next(HashSet<CardInstanceId> refused)
    {
        BattleSnapshot snapshot = _stage.Snapshot;
        foreach (CardSnapshot card in snapshot.Deck.Hand.OrderByDescending(card => card.Cost.Energy.EffectiveCost))
        {
            if (card.Cost.IsAffordable && !refused.Contains(card.InstanceId) &&
                BoardTargets.For(_stage.Battle, snapshot, card) is { } hex)
            {
                return (card, hex);
            }
        }

        return null;
    }
}
