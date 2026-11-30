using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A synthesized mouse over the board. Each event goes through the viewport's own input path, so the board receives
/// it in <c>_GuiInput</c>, and the mouse entering and leaving it, exactly as from a real mouse. A press and its release
/// never share a frame: <see cref="Click"/> lets a hashed frame pass between them, as a real click does.
/// </summary>
internal sealed class BoardPointer
{
    private const string CameraName = "BattleCamera3D";

    // Inside the board's rect but over the void beyond its far edge, where no hex lies under the pointer.
    private static readonly Vector2 OffTheHexesOffset = new(12.0f, 12.0f);

    // Beyond the board's rect, up and to the left of it, where the pointer has left the board.
    private static readonly Vector2 OutsideTheBoardOffset = new(-40.0f, -40.0f);

    private readonly HexBoard3DView _board;
    private MouseButtonMask _held;

    public BoardPointer(HexBoard3DView board)
    {
        _board = board;
    }

    /// <summary>A viewport point inside the board's rect but over the void beyond its far edge, where no hex lies.</summary>
    public Vector2 OffTheHexes => _board.GlobalPosition + OffTheHexesOffset;

    /// <summary>A viewport point beyond the board's rect, where the pointer has left the board.</summary>
    public Vector2 OutsideTheBoard => _board.GlobalPosition + OutsideTheBoardOffset;

    /// <summary>The viewport point over the centre of <paramref name="hex"/>, projected through the board's own camera.</summary>
    public Vector2 Over(HexCoord hex)
    {
        Camera3D camera = _board.FindChild(CameraName, recursive: true, owned: false) as Camera3D
            ?? throw new InvalidOperationException($"The board has no {CameraName} to aim the pointer with.");
        Vector2 viewportSize = camera.GetViewport().GetVisibleRect().Size;
        Vector2 onCamera = camera.UnprojectPosition(BoardGeometry.HexToWorld3D(hex));
        return _board.GlobalPosition + (onCamera * (_board.Size / viewportSize));
    }

    /// <summary>Moves the pointer over the centre of <paramref name="hex"/>.</summary>
    public void Hover(HexCoord hex) => MoveTo(Over(hex));

    /// <summary>Moves the pointer over <paramref name="hex"/> and presses the left button there.</summary>
    public void PressHex(HexCoord hex)
    {
        Hover(hex);
        Press(Over(hex), MouseButton.Left);
    }

    /// <summary>Releases the left button over <paramref name="hex"/>, where the pointer already is.</summary>
    public void ReleaseOver(HexCoord hex) => Release(Over(hex), MouseButton.Left);

    public void MoveTo(Vector2 position) =>
        Push(new InputEventMouseMotion { Position = position, GlobalPosition = position, ButtonMask = _held });

    public void Press(Vector2 position, MouseButton button)
    {
        _held |= MaskOf(button);
        Push(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = button, Pressed = true, ButtonMask = _held });
    }

    public void Release(Vector2 position, MouseButton button)
    {
        _held &= ~MaskOf(button);
        Push(new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = button, Pressed = false, ButtonMask = _held });
    }

    /// <summary>
    /// A left click on <paramref name="hex"/> whose press raises HexClicked: <paramref name="answer"/> runs right after
    /// the press, where BattleScreen answers the event, and the release follows a hashed frame later.
    /// </summary>
    public IEnumerable<GoldenCue> ClickHex(HexCoord hex, Action answer)
    {
        PressHex(hex);
        answer();
        yield return GoldenCue.Wait(1);
        ReleaseOver(hex);
    }

    /// <summary>A press at one point and, after a hashed frame, its release there, with no motion between.</summary>
    public IEnumerable<GoldenCue> Click(Vector2 position, MouseButton button)
    {
        Press(position, button);
        yield return GoldenCue.Wait(1);
        Release(position, button);
    }

    private static MouseButtonMask MaskOf(MouseButton button) => button switch
    {
        MouseButton.Left => MouseButtonMask.Left,
        MouseButton.Right => MouseButtonMask.Right,
        _ => throw new ArgumentOutOfRangeException(nameof(button), button, "The board golden only presses the left and right buttons."),
    };

    // In viewport coordinates, so the window's size and stretch, which a headless run doesn't fix, never move a point.
    private void Push(InputEvent input) => _board.GetViewport().PushInput(input, inLocalCoords: true);
}
