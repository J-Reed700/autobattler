using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// A synthesized mouse and keyboard over a room screen. Each event goes through the viewport's own input path, so the
/// screen's controls receive it, and the pointer entering and leaving them, exactly as from a real device, and what no
/// control handles reaches the scene's <see cref="UnhandledInputSentinel"/>. A press and its release never share a
/// frame: a hashed frame passes between them, as in a real click.
/// </summary>
internal sealed class RoomPointer
{
    private readonly Viewport _viewport;
    private MouseButtonMask _held;

    public RoomPointer(Viewport viewport)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        _viewport = viewport;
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
    public IEnumerable<GoldenCue> ClickAt(Vector2 point)
    {
        MoveTo(point);
        return Tap(point, MouseButton.Left);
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

    private IEnumerable<GoldenCue> Tap(Vector2 point, MouseButton button)
    {
        _held |= MaskOf(button);
        Push(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = button, Pressed = true, ButtonMask = _held });
        yield return GoldenCue.Wait(1);
        _held &= ~MaskOf(button);
        Push(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = button, Pressed = false, ButtonMask = _held });
    }

    private void MoveTo(Vector2 point) =>
        Push(new InputEventMouseMotion { Position = point, GlobalPosition = point, ButtonMask = _held });

    // The wheel's notches hold no button down.
    private static MouseButtonMask MaskOf(MouseButton button) => button switch
    {
        MouseButton.Left => MouseButtonMask.Left,
        MouseButton.WheelUp or MouseButton.WheelDown => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, "A room golden only clicks the left button and turns the wheel."),
    };

    private static Vector2 CentreOf(Control control) => control.GetGlobalRect().GetCenter();

    // In viewport coordinates, so the window's size and stretch, which a headless run doesn't fix, never move a point.
    private void Push(InputEvent input) => _viewport.PushInput(input, inLocalCoords: true);
}
