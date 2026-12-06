using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Camera;

/// <summary>
/// Maps between the 3D scene and the board Control's own pixels, through the camera and the viewport the scene
/// renders into at its own resolution.
/// </summary>
internal sealed class BoardProjection
{
    private readonly Control _board;
    private readonly SubViewport _viewport;
    private readonly Camera3D _camera;
    private readonly Func<BoardSpace> _currentSpace;

    public BoardProjection(Control board, SubViewport viewport, Camera3D camera, Func<BoardSpace> currentSpace)
    {
        _board = board;
        _viewport = viewport;
        _camera = camera;
        _currentSpace = currentSpace;
    }

    /// <summary>Whether the camera is in the tree and the viewport has a size, so points can be projected at all.</summary>
    public bool CanProject => _camera.IsInsideTree() && _viewport.Size.X > 1 && _viewport.Size.Y > 1;

    public bool TryProject(Vector3 worldPos, out Vector2 screenPos)
    {
        if (!CanProject || _camera.IsPositionBehind(worldPos))
        {
            screenPos = Vector2.Zero;
            return false;
        }

        Vector2 raw = _camera.UnprojectPosition(worldPos);
        Vector2 size = _board.Size;
        float invX = size.X > 1.0f ? size.X / _viewport.Size.X : 1.0f;
        float invY = size.Y > 1.0f ? size.Y / _viewport.Size.Y : 1.0f;
        screenPos = new Vector2(raw.X * invX, raw.Y * invY);
        return true;
    }

    /// <summary>
    /// The board hex under <paramref name="localPos"/>, or null when the pointer is off the board. Returns false,
    /// picking nothing, while points can't be projected.
    /// </summary>
    public bool TryPickHex(Vector2 localPos, out HexCoord? hex)
    {
        hex = null;
        if (!CanProject)
        {
            return false;
        }

        Vector2 size = _board.Size;
        float sx = size.X > 1.0f ? _viewport.Size.X / size.X : 1.0f;
        float sy = size.Y > 1.0f ? _viewport.Size.Y / size.Y : 1.0f;
        Vector2 vpPos = new(localPos.X * sx, localPos.Y * sy);

        Vector3 rayOrigin = _camera.ProjectRayOrigin(vpPos);
        Vector3 rayDir = _camera.ProjectRayNormal(vpPos);
        if (Mathf.Abs(rayDir.Y) > 1e-5f)
        {
            // Where the ray meets the plane of the slabs' top faces.
            float t = (BoardGeometry.HexTopY - rayOrigin.Y) / rayDir.Y;
            if (t > 0.0f)
            {
                BoardSpace space = _currentSpace();
                HexCoord candidate = space.World3DToHex(rayOrigin + (rayDir * t));
                hex = space.Board.IsInBounds(candidate) ? candidate : null;
            }
        }

        return true;
    }
}
