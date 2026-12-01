using AstralBreach.Application.Snapshots;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// The steps a room golden is made of, each ending in a labelled full checkpoint: entering the room, showing a made
/// snapshot, and the pointer's and keyboard's actions. A scenario lists its steps with <see cref="InOrder"/>, which
/// starts each one only when the one before has played out, so every step finds its controls in the screen as the
/// steps before left it.
/// </summary>
internal sealed class RoomSteps
{
    private readonly RoomStage _stage;
    private readonly RoomPointer _pointer;

    public RoomSteps(RoomStage stage, RoomPointer pointer)
    {
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(pointer);
        _stage = stage;
        _pointer = pointer;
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

    /// <summary>Runs <paramref name="call"/>, a call a screen offers its other callers, such as the smoke test's hooks.</summary>
    public static IEnumerable<GoldenCue> Call(Action call, string label)
    {
        call();
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>A left click on <paramref name="control"/>, the release a hashed frame after the press.</summary>
    public IEnumerable<GoldenCue> Click(Control control, string label) => Then(_pointer.Click(control), label);

    /// <summary>A left click on a spot of the screen no control of its own claims.</summary>
    public IEnumerable<GoldenCue> ClickAt(Vector2 point, string label) => Then(_pointer.ClickAt(point), label);

    /// <summary><paramref name="notches"/> notches of <paramref name="wheel"/> over <paramref name="scroll"/>, each pressed a hashed frame before its release.</summary>
    public IEnumerable<GoldenCue> Wheel(ScrollContainer scroll, MouseButton wheel, int notches, string label)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(notches, 1);
        for (int notch = 0; notch < notches; notch++)
        {
            foreach (GoldenCue cue in _pointer.Wheel(scroll, wheel))
            {
                yield return cue;
            }
        }

        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>
    /// Turns the wheel over <paramref name="scroll"/> a notch at a time towards <paramref name="target"/> until the
    /// target shows whole in it, as a player scrolls to a control before pointing at it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The scroll area stops before the target shows whole.</exception>
    public IEnumerable<GoldenCue> Reveal(ScrollContainer scroll, Control target, string label)
    {
        while (!scroll.GetGlobalRect().Encloses(target.GetGlobalRect()))
        {
            int before = scroll.ScrollVertical;
            MouseButton wheel = target.GetGlobalRect().Position.Y < scroll.GetGlobalRect().Position.Y
                ? MouseButton.WheelUp
                : MouseButton.WheelDown;
            foreach (GoldenCue cue in _pointer.Wheel(scroll, wheel))
            {
                yield return cue;
            }

            if (scroll.ScrollVertical == before)
            {
                throw new InvalidOperationException($"{scroll.GetPath()} stops before {target.GetPath()} shows whole.");
            }
        }

        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>A press and release of <paramref name="key"/>, which no room screen answers.</summary>
    public IEnumerable<GoldenCue> Key(Key key, string label) => Then(_pointer.Key(key), label);

    private static IEnumerable<GoldenCue> Then(IEnumerable<GoldenCue> input, string label) =>
        input.Append(GoldenCue.Checkpoint(label));
}
