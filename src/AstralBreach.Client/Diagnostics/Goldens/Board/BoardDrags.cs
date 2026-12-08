using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Dragging a unit placed this round: dropped on a free hex and on another placed unit, both accepted; a quick click
/// that drifts onto the next hex, still a click on the unit; dragged back to where it started and off the hexes, both
/// cancelled; dropped where it can't go, which the battle refuses; and a press dropped by a right click before it
/// became a drag. Every press and release has a frame of its own.
/// </summary>
internal sealed class BoardDrags
{
    // How far a drifted click moves between press and release: less than the board's 8 px drag threshold.
    private const float Drift = 6.0f;

    // Less than the board's 8 px drag threshold, so the press stays a click candidate.
    private static readonly Vector2 Jitter = new(3.0f, 0.0f);

    private readonly BoardStage _stage;
    private readonly Func<UnitSnapshot> _dragged;
    private readonly Func<UnitSnapshot> _other;

    public BoardDrags(BoardStage stage, Func<UnitSnapshot> dragged, Func<UnitSnapshot> other)
    {
        _stage = stage;
        _dragged = dragged;
        _other = other;
    }

    public IEnumerable<GoldenCue> Play() => Accepted().Concat(DriftedClick()).Concat(Cancelled()).Concat(Refused());

    private BoardPointer Pointer => _stage.Pointer;

    private IEnumerable<GoldenCue> Accepted()
    {
        UnitSnapshot unit = _dragged();
        Vector2 start = Pointer.Over(unit.Position);
        Pointer.Press(start, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.MoveTo(start + Jitter);
        yield return GoldenCue.Checkpoint("pressed on the bulwark, moved less than a drag");

        HexCoord free = BoardHexes.FreeMove(_stage.Session, unit.Id);
        foreach (GoldenCue cue in DragTo(_stage, unit, free, "dragging the bulwark over a free hex"))
        {
            yield return cue;
        }

        unit = _dragged();
        Pointer.Press(Pointer.Over(unit.Position), MouseButton.Left);
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in DragTo(_stage, unit, _other().Position, "dragging the bulwark over the battery"))
        {
            yield return cue;
        }
    }

    /// <summary>
    /// Drags the unit pressed on <paramref name="stage"/>'s board to <paramref name="destination"/> and drops it there:
    /// the board asks for the move, and BattleScreen makes it.
    /// </summary>
    public static IEnumerable<GoldenCue> DragTo(BoardStage stage, UnitSnapshot unit, HexCoord destination, string label)
    {
        stage.Pointer.Hover(destination);
        stage.NotePickup(unit.Id);
        yield return GoldenCue.Checkpoint(label);
        stage.Pointer.ReleaseOver(destination);
        stage.Execute(session => session.Execute(new RepositionUnitCommand(unit.Id, destination)));
        foreach (GoldenCue cue in BoardWatch.Frames($"{label}, dropped", 30))
        {
            yield return cue;
        }
    }

    // A press just short of the next hex and a release just over it, less than a drag apart: still a quick click on
    // the unit pressed, which BattleScreen answers by picking it up.
    private IEnumerable<GoldenCue> DriftedClick()
    {
        UnitSnapshot unit = _dragged();
        HexCoord next = BoardHexes.FirstOn(_stage.Session.Board, "hex beside the bulwark", hex => hex.DistanceTo(unit.Position) == 1);
        (Vector2 press, Vector2 release) = AcrossTheEdge(unit.Position, next);
        Pointer.MoveTo(press);
        if (_stage.HoveredHex != unit.Position)
        {
            throw new InvalidOperationException($"The drifted click's press at {press} is not over the bulwark's hex {unit.Position}.");
        }

        Pointer.Press(press, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.MoveTo(release);
        yield return GoldenCue.Checkpoint("pressed on the bulwark, drifted onto the next hex, less than a drag");
        Pointer.Release(release, MouseButton.Left);
        _stage.PickUp(unit.Id);
        yield return GoldenCue.Checkpoint("released over the next hex: a quick click that picked the bulwark up");
        _stage.ClearSelection();
        yield return GoldenCue.Checkpoint("selection cleared after the drifted click");
    }

    // The first point a pixel-by-pixel walk from one hex's centre toward the next's finds over the next hex, and the
    // point Drift pixels back along the walk, which is still over the first.
    private (Vector2 Press, Vector2 Release) AcrossTheEdge(HexCoord from, HexCoord to)
    {
        Vector2 start = Pointer.Over(from);
        Vector2 end = Pointer.Over(to);
        Vector2 step = (end - start).Normalized();
        for (float walked = 0.0f; walked <= start.DistanceTo(end); walked += 1.0f)
        {
            Vector2 point = start + (step * walked);
            Pointer.MoveTo(point);
            if (_stage.HoveredHex == to)
            {
                return (point - (step * Drift), point);
            }
        }

        throw new InvalidOperationException($"A walk from {from} to {to} never reached {to}.");
    }

    private IEnumerable<GoldenCue> Cancelled()
    {
        UnitSnapshot unit = _dragged();
        Vector2 start = Pointer.Over(unit.Position);
        Pointer.Press(start, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.Hover(BoardHexes.FreeMove(_stage.Session, unit.Id));
        _stage.NotePickup(unit.Id);
        Pointer.MoveTo(start);
        yield return GoldenCue.Checkpoint("dragged away and back to where it started");
        Pointer.Release(start, MouseButton.Left);
        _stage.NotePickup(null);
        yield return GoldenCue.Checkpoint("dropped where it started, so the drag was cancelled");

        Pointer.Press(start, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.MoveTo(Pointer.OffTheHexes);
        _stage.NotePickup(unit.Id);
        yield return GoldenCue.Checkpoint("dragged off the hexes");
        Pointer.Release(Pointer.OffTheHexes, MouseButton.Left);
        _stage.NotePickup(null);
        yield return GoldenCue.Checkpoint("dropped off the hexes, so the drag was cancelled");

        Pointer.Press(start, MouseButton.Left);
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in Pointer.Click(start, MouseButton.Right))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a right click dropped a press before it became a drag");
        Pointer.Release(start, MouseButton.Left);
        yield return GoldenCue.Checkpoint("the left button released after the right click");
    }

    private IEnumerable<GoldenCue> Refused()
    {
        UnitSnapshot unit = _dragged();
        HexCoord enemyHex = BoardHexes.EmptyIn(_stage.Session, Faction.Enemy);
        Pointer.Press(Pointer.Over(unit.Position), MouseButton.Left);
        yield return GoldenCue.Wait(1);
        Pointer.Hover(enemyHex);
        _stage.NotePickup(unit.Id);
        yield return GoldenCue.Checkpoint("dragging the bulwark over a hex it can't go to");

        // The board asks for the move; the battle refuses it, and BattleScreen drops the pickup and refreshes.
        Pointer.ReleaseOver(enemyHex);
        _stage.ExecuteRefused(session => session.Execute(new RepositionUnitCommand(unit.Id, enemyHex)));
        foreach (GoldenCue cue in BoardWatch.Frames("dropped where it can't go, so the battle refused the move", 30))
        {
            yield return cue;
        }
    }
}
