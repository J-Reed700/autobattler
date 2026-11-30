using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>The pointer over the board with nothing selected: hovering, clicking and leaving.</summary>
internal sealed class BoardPointing
{
    private readonly BoardStage _stage;

    public BoardPointing(BoardStage stage)
    {
        _stage = stage;
    }

    private BoardPointer Pointer => _stage.Pointer;

    public IEnumerable<GoldenCue> Play()
    {
        BattleSnapshot snapshot = _stage.Snapshot;
        HexCoord empty = BoardHexes.First("empty hex", hex => BoardHexes.IsEmpty(snapshot, hex));
        UnitSnapshot commander = BoardHexes.Unit(snapshot, "commander", u => u.Profile.UnitClass == UnitClass.Commander);

        Pointer.Hover(empty);
        yield return GoldenCue.Checkpoint("pointer over an empty hex");
        Pointer.Hover(commander.Position);
        yield return GoldenCue.Checkpoint("pointer over the commander, who can't be dragged");
        Pointer.MoveTo(Pointer.OffTheHexes);
        yield return GoldenCue.Checkpoint("pointer over the void beyond the hexes");
        foreach (GoldenCue cue in Pointer.Click(Pointer.OffTheHexes, MouseButton.Left))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a click on the void does nothing");

        // BattleScreen ignores a click on an empty hex with nothing selected.
        Pointer.PressHex(empty);
        yield return GoldenCue.Checkpoint("pressed on an empty hex");
        Pointer.ReleaseOver(empty);
        yield return GoldenCue.Checkpoint("released on the empty hex");
        Pointer.MoveTo(Pointer.OutsideTheBoard);
        yield return GoldenCue.Checkpoint("pointer left the board");
    }
}
