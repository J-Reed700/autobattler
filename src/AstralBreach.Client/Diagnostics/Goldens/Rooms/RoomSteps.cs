using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// The room's own steps a room golden is made of, each ending in a labelled full checkpoint: entering the room,
/// showing a made snapshot, looking at the screen as it stands, and calling a screen's hooks; the pointer's and
/// keyboard's are <see cref="PointerSteps"/>'.
/// A scenario lists its steps with <see cref="InOrder"/>, which starts each one only when the one before has played
/// out, so every step finds its controls in the screen as the steps before left it.
/// </summary>
internal sealed class RoomSteps
{
    private readonly RoomStage _stage;

    public RoomSteps(RoomStage stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        _stage = stage;
    }

    /// <summary>Plays <paramref name="steps"/> one after another, starting each when the one before has finished.</summary>
    public static IEnumerable<GoldenCue> InOrder(params Func<IEnumerable<GoldenCue>>[] steps) => steps.SelectMany(step => step());

    /// <summary>Enters the room afresh, as arriving from the map does.</summary>
    public IEnumerable<GoldenCue> Enter(string label)
    {
        _stage.Enter();
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>Shows a snapshot the golden made for a state the run can't reach quickly.</summary>
    public IEnumerable<GoldenCue> Show(RunSnapshot snapshot, string label)
    {
        _stage.Show(snapshot);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>A checkpoint of the screen as the steps before left it, such as a screen added but not yet shown.</summary>
    public static IEnumerable<GoldenCue> Look(string label)
    {
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>Runs <paramref name="call"/>, a call a screen offers its other callers, such as the smoke test's hooks.</summary>
    public static IEnumerable<GoldenCue> Call(Action call, string label)
    {
        call();
        yield return GoldenCue.Checkpoint(label);
    }
}
