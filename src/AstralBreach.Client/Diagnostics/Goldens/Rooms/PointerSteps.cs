using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// The pointer's and keyboard's steps a golden is made of, each ending in a labelled full checkpoint. A golden lists
/// them with <see cref="RoomSteps.InOrder"/>, a room golden beside its <see cref="RoomSteps"/>.
/// </summary>
internal sealed class PointerSteps
{
    private readonly RoomPointer _pointer;

    public PointerSteps(RoomPointer pointer)
    {
        ArgumentNullException.ThrowIfNull(pointer);
        _pointer = pointer;
    }

    /// <summary>The pointer moved over <paramref name="control"/>, which must be the control it lands on.</summary>
    public IEnumerable<GoldenCue> Hover(Control control, string label)
    {
        _pointer.Hover(control);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The pointer moved over the centre of <paramref name="control"/>, whichever control takes it there.</summary>
    public IEnumerable<GoldenCue> Point(Control control, string label)
    {
        _pointer.Over(control);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>The pointer moved to a spot of the screen no control of its own claims.</summary>
    public IEnumerable<GoldenCue> PointAt(Vector2 point, string label)
    {
        _pointer.To(point);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>A left click on <paramref name="control"/>, the release a hashed frame after the press.</summary>
    public IEnumerable<GoldenCue> Click(Control control, string label) => Then(_pointer.Click(control), label);

    /// <summary>A left click on a spot of the screen no control of its own claims.</summary>
    public IEnumerable<GoldenCue> ClickAt(Vector2 point, string label) => Then(_pointer.ClickAt(point), label);

    /// <summary>A click of <paramref name="button"/> on whatever lies at <paramref name="point"/>.</summary>
    public IEnumerable<GoldenCue> ClickAt(Vector2 point, MouseButton button, string label) =>
        Then(_pointer.ClickAt(point, button), label);

    /// <summary>The pointer moves to <paramref name="point"/>, over whatever lies there, and rests there.</summary>
    public IEnumerable<GoldenCue> MoveTo(Vector2 point, string label)
    {
        _pointer.MoveTo(point);
        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>A drag with <paramref name="button"/> along <paramref name="path"/>, each move a hashed frame after the last.</summary>
    public IEnumerable<GoldenCue> Drag(MouseButton button, IReadOnlyList<Vector2> path, string label) =>
        Then(_pointer.Drag(button, path), label);

    /// <summary>
    /// <paramref name="notches"/> notches of <paramref name="wheel"/> over <paramref name="control"/>, such as a scroll
    /// area, each pressed a hashed frame before its release.
    /// </summary>
    public IEnumerable<GoldenCue> Wheel(Control control, MouseButton wheel, int notches, string label)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(notches, 1);
        for (int notch = 0; notch < notches; notch++)
        {
            foreach (GoldenCue cue in _pointer.Wheel(control, wheel))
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

    /// <summary>A press and release of <paramref name="key"/>, the release a hashed frame after the press.</summary>
    public IEnumerable<GoldenCue> Key(Key key, string label) => Then(_pointer.Key(key), label);

    private static IEnumerable<GoldenCue> Then(IEnumerable<GoldenCue> input, string label) =>
        input.Append(GoldenCue.Checkpoint(label));
}
