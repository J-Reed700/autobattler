using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>The commander's step: a click on the commander turns step mode on, and a click on a hex it can reach steps there.</summary>
internal sealed class BoardCommanderStep
{
    private readonly BoardStage _stage;

    public BoardCommanderStep(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        UnitSnapshot commander = BoardHexes.Unit(_stage.Snapshot, "commander", u => u.Profile.UnitClass == UnitClass.Commander);

        // The commander can't be dragged, so a press on it raises HexClicked, and BattleScreen turns step mode on.
        foreach (GoldenCue cue in _stage.Pointer.ClickHex(commander.Position, _stage.ToggleCommanderStep))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a click on the commander turned step mode on");

        HexCoord step = BoardHexes.First("hex the commander can step to", hex => hex != commander.Position && _stage.Session.CanMoveCommanderTo(hex));
        _stage.Pointer.Hover(step);
        yield return GoldenCue.Checkpoint("step mode, pointer over a hex the commander can step to");
        _stage.Pointer.Hover(BoardHexes.EmptyIn(_stage.Snapshot, Faction.Enemy));
        yield return GoldenCue.Checkpoint("step mode, pointer over a hex the commander can't step to");

        foreach (GoldenCue cue in _stage.Pointer.ClickHex(step, () => _stage.Execute(session => session.Execute(new MoveCommanderCommand(step)))))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in BoardWatch.Frames("the commander stepped", 30))
        {
            yield return cue;
        }
    }
}
