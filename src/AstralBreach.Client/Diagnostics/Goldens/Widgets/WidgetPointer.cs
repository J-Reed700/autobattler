using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// A synthesized mouse over a widget golden. Each event goes through the viewport's own input path, so a widget
/// receives it in <c>_GuiInput</c>, and the mouse entering and leaving it, exactly as from a real mouse. A press and
/// its release never share a frame: <see cref="Click"/> writes a full checkpoint between them.
/// </summary>
internal sealed class WidgetPointer
{
    private readonly Node _scene;
    private Vector2 _position;
    private MouseButtonMask _held;

    public WidgetPointer(Node scene)
    {
        ArgumentNullException.ThrowIfNull(scene);
        _scene = scene;
    }

    /// <summary>Moves the pointer to <paramref name="position"/>, in viewport coordinates.</summary>
    public void MoveTo(Vector2 position)
    {
        _position = position;
        Push(new InputEventMouseMotion { Position = position, GlobalPosition = position, ButtonMask = _held });
    }

    /// <summary>
    /// A click of <paramref name="button"/> where the pointer is: the press, a full checkpoint labelled
    /// <paramref name="label"/>, then the release and a hashed frame.
    /// </summary>
    public IEnumerable<GoldenCue> Click(string label, MouseButton button = MouseButton.Left)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        Button(button, pressed: true);
        yield return GoldenCue.Checkpoint($"{label}: pressed");
        Button(button, pressed: false);
        yield return GoldenCue.Wait(1);
    }

    private static MouseButtonMask MaskOf(MouseButton button) => button switch
    {
        MouseButton.Left => MouseButtonMask.Left,
        MouseButton.Right => MouseButtonMask.Right,
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, "The pointer clicks only the left and right buttons."),
    };

    private void Button(MouseButton button, bool pressed)
    {
        _held = pressed ? MaskOf(button) : 0;
        Push(new InputEventMouseButton
        {
            Position = _position,
            GlobalPosition = _position,
            ButtonIndex = button,
            Pressed = pressed,
            ButtonMask = _held,
        });
    }

    // In viewport coordinates, so the window's size and stretch, which a headless run doesn't fix, never move a point.
    private void Push(InputEvent input) => _scene.GetViewport().PushInput(input, inLocalCoords: true);
}
