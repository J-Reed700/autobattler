using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>Plays a hand card the way a player does: select it, point at a hex, click, and BattleScreen plays it there.</summary>
internal sealed class BoardPlays
{
    private readonly BoardStage _stage;

    public BoardPlays(BoardStage stage)
    {
        _stage = stage;
    }

    /// <summary>
    /// Plays the hand card <paramref name="cardId"/> on the hex <paramref name="target"/> picks once the card is
    /// selected, and watches until every effect the play spawned has ended.
    /// </summary>
    public IEnumerable<GoldenCue> ByClick(string cardId, Func<BattleSnapshot, HexCoord> target)
    {
        CardSnapshot card = BoardHexes.Card(_stage.Snapshot, cardId);
        HexCoord hex = target(_stage.Snapshot);
        Point(card, hex);
        yield return GoldenCue.Checkpoint(SelectedLabel(card, hex));
        foreach (GoldenCue cue in Click(card, hex))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in BoardWatch.UntilEffectsEnd($"{cardId} played on {hex}", _stage.Board))
        {
            yield return cue;
        }
    }

    /// <summary>Plays <paramref name="card"/> on <paramref name="hex"/>, with the state hashed before the click and written in full after.</summary>
    public IEnumerable<GoldenCue> Played(CardSnapshot card, HexCoord hex)
    {
        Point(card, hex);
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in Click(card, hex))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint($"{card.DefId.Value} played on {hex}");
    }

    /// <summary>Plays <paramref name="card"/> on <paramref name="hex"/>, with the state hashed before the click and after.</summary>
    public IEnumerable<GoldenCue> Hashed(CardSnapshot card, HexCoord hex)
    {
        Point(card, hex);
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in Click(card, hex))
        {
            yield return cue;
        }

        yield return GoldenCue.Wait(1);
    }

    private static string SelectedLabel(CardSnapshot card, HexCoord hex) => $"{card.DefId.Value} selected, pointer over {hex}";

    private void Point(CardSnapshot card, HexCoord hex)
    {
        _stage.Select(card);
        _stage.Pointer.Hover(hex);
    }

    private IEnumerable<GoldenCue> Click(CardSnapshot card, HexCoord hex)
    {
        // The press raises HexClicked; BattleScreen plays the card there, or untargeted for a card that takes no target.
        HexCoord? targetHex = card.Profile.TargetRule == CardTargetRule.None ? null : hex;
        return _stage.Pointer.ClickHex(hex, () => _stage.Execute(session => session.Execute(new PlayCardCommand(card.InstanceId, targetHex))));
    }
}
