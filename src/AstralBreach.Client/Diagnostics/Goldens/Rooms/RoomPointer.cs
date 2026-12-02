using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// A synthesized mouse and keyboard over a room screen. Each event goes through the viewport's own input path, so the
/// screen's controls receive it, and the pointer entering and leaving them, exactly as from a real device, and what no
/// control handles reaches the scene's <see cref="UnhandledInputSentinel"/>. A press and its release never share a
/// frame: a hashed frame passes between them, as in a real click. A pointer made <see cref="ThroughDevice"/> enters
/// its input through the engine's Input instead, as a real device does.
/// </summary>
internal sealed class RoomPointer
{
    private readonly Viewport _viewport;
    private readonly Action<InputEvent> _push;
    private MouseButtonMask _held;

    public RoomPointer(Viewport viewport)
        : this(viewport, PushInto(viewport))
    {
    }

    private RoomPointer(Viewport viewport, Action<InputEvent> push)
    {
        _viewport = viewport;
        _push = push;
    }

    /// <summary>
    /// A pointer whose input enters as a real device's does: through the engine's Input, which notes where the mouse
    /// is and hands each event to the window at once. So a control that asks the engine where the mouse is, rather than
    /// reading the event, finds it where the event says. The window's points must be the viewport's, as they are once
    /// <see cref="ScreenPlacement"/> opens the window at the game's size.
    /// </summary>
    public static RoomPointer ThroughDevice(Viewport viewport)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        return new RoomPointer(viewport, input =>
        {
            if (!viewport.GetFinalTransform().IsEqualApprox(Transform2D.Identity))
            {
                throw new InvalidOperationException("The window's points aren't the viewport's: open it at the game's size first.");
            }

            Input.ParseInputEvent(input);
            Input.FlushBufferedEvents();
        });
    }

    /// <summary>Moves the pointer over the centre of <paramref name="control"/>, which must be what it lands on.</summary>
    /// <exception cref="InvalidOperationException">Another control, or none, is under the pointer there.</exception>
    public void Hover(Control control)
    {
        MoveTo(CentreOf(control));
        Control? hovered = _viewport.GuiGetHoveredControl();
        if (hovered != control)
        {
            throw new InvalidOperationException(
                $"The pointer over {control.GetPath()} lands on {hovered?.GetPath().ToString() ?? "no control"}.");
        }
    }

    /// <summary>
    /// Moves the pointer over the centre of <paramref name="control"/>, whichever control takes it there: a control
    /// that lets the pointer through, such as a label, leaves it to the controls behind it.
    /// </summary>
    public void Over(Control control) => MoveTo(CentreOf(control));

    /// <summary>Moves the pointer to <paramref name="point"/>, a spot no control of its own claims.</summary>
    public void To(Vector2 point) => MoveTo(point);

    /// <summary>
    /// A left click on <paramref name="control"/>: the pointer hovers it and presses, and after a hashed frame releases,
    /// which is when a button raises its press.
    /// </summary>
    public IEnumerable<GoldenCue> Click(Control control)
    {
        Hover(control);
        return Tap(CentreOf(control), MouseButton.Left);
    }

    /// <summary>A left click on whatever lies at <paramref name="point"/>, a spot no control of its own claims.</summary>
    public IEnumerable<GoldenCue> ClickAt(Vector2 point) => ClickAt(point, MouseButton.Left);

    /// <summary>A click of <paramref name="button"/> on whatever lies at <paramref name="point"/>.</summary>
    public IEnumerable<GoldenCue> ClickAt(Vector2 point, MouseButton button)
    {
        MoveTo(point);
        return Tap(point, button);
    }

    /// <summary>
    /// A drag with <paramref name="button"/> along <paramref name="path"/>: the pointer presses at the first point, then
    /// moves to each next one a hashed frame apart with the button held, and a hashed frame later releases at the last.
    /// </summary>
    /// <exception cref="ArgumentException">The path has fewer than two points.</exception>
    public IEnumerable<GoldenCue> Drag(MouseButton button, IReadOnlyList<Vector2> path)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (path.Count < 2)
        {
            throw new ArgumentException("A drag runs between at least two points.", nameof(path));
        }

        return DragAlong(button, path);
    }

    /// <summary>One notch of <paramref name="wheel"/> with the pointer over the centre of <paramref name="control"/>.</summary>
    public IEnumerable<GoldenCue> Wheel(Control control, MouseButton wheel)
    {
        MoveTo(CentreOf(control));
        return Tap(CentreOf(control), wheel);
    }

    /// <summary>A press of <paramref name="key"/> and, after a hashed frame, its release.</summary>
    public IEnumerable<GoldenCue> Key(Key key)
    {
        Push(new InputEventKey { Keycode = key, Pressed = true });
        yield return GoldenCue.Wait(1);
        Push(new InputEventKey { Keycode = key, Pressed = false });
    }

    /// <summary>Moves the pointer to <paramref name="point"/>, over whatever lies there, with the buttons it holds.</summary>
    public void MoveTo(Vector2 point) =>
        Push(new InputEventMouseMotion { Position = point, GlobalPosition = point, ButtonMask = _held });

    private IEnumerable<GoldenCue> Tap(Vector2 point, MouseButton button)
    {
        Press(point, button);
        yield return GoldenCue.Wait(1);
        Release(point, button);
    }

    private IEnumerable<GoldenCue> DragAlong(MouseButton button, IReadOnlyList<Vector2> path)
    {
        MoveTo(path[0]);
        Press(path[0], button);
        foreach (Vector2 point in path.Skip(1))
        {
            yield return GoldenCue.Wait(1);
            MoveTo(point);
        }

        yield return GoldenCue.Wait(1);
        Release(path[^1], button);
    }

    private void Press(Vector2 point, MouseButton button)
    {
        _held |= MaskOf(button);
        Push(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = button, Pressed = true, ButtonMask = _held });
    }

    private void Release(Vector2 point, MouseButton button)
    {
        _held &= ~MaskOf(button);
        Push(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = button, Pressed = false, ButtonMask = _held });
    }

    // The wheel's notches hold no button down.
    private static MouseButtonMask MaskOf(MouseButton button) => button switch
    {
        MouseButton.Left => MouseButtonMask.Left,
        MouseButton.Right => MouseButtonMask.Right,
        MouseButton.WheelUp or MouseButton.WheelDown => 0,
        _ => throw new ArgumentOutOfRangeException(
            nameof(button), button, "A golden pointer only presses the left and right buttons and turns the wheel."),
    };

    private static Vector2 CentreOf(Control control) => control.GetGlobalRect().GetCenter();

    private void Push(InputEvent input) => _push(input);

    // In viewport coordinates, so the window's size and stretch, which a headless run doesn't fix, never move a point.
    private static Action<InputEvent> PushInto(Viewport viewport)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        return input => viewport.PushInput(input, inLocalCoords: true);
    }
}
