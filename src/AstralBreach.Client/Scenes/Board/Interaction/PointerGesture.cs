using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>
/// What the pointer is doing on the board: where it is, the hex under it, and a press on a unit that becomes a drag
/// once the pointer moves far enough.
/// </summary>
internal sealed class PointerGesture
{
    private const float DragStartDistance = 8.0f;

    private Vector2 _dragStart;

    public HexCoord? HoveredHex { get; private set; }

    /// <summary>The pointer's last position in the board's own coordinates.</summary>
    public Vector2 PointerPosition { get; private set; }

    /// <summary>The unit a press landed on, which a drag or a quick click picks up.</summary>
    public UnitId? DragCandidate { get; private set; }

    public HexCoord DragOrigin { get; private set; }

    public bool IsDragging { get; private set; }

    public void PointAt(Vector2 position) => PointerPosition = position;

    public void Hover(HexCoord? hex) => HoveredHex = hex;

    public void ArmDrag(UnitId unit, HexCoord origin, Vector2 pressedAt)
    {
        DragCandidate = unit;
        DragOrigin = origin;
        _dragStart = pressedAt;
        IsDragging = false;
    }

    /// <summary>Whether the pointer, now at <paramref name="position"/>, has moved far enough to turn the press into a drag.</summary>
    public bool ShouldStartDragging(Vector2 position) =>
        DragCandidate.HasValue && !IsDragging && position.DistanceTo(_dragStart) >= DragStartDistance;

    public void StartDragging() => IsDragging = true;

    public void DisarmDrag()
    {
        DragCandidate = null;
        IsDragging = false;
    }
}
