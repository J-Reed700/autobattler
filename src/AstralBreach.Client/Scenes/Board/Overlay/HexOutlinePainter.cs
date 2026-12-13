using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>Projects a board hex's six top-face corners and strokes its outline on the 2D tactical overlay.</summary>
internal static class HexOutlinePainter
{
    private const int Sides = 6;

    /// <summary>Draws a closed polyline outline around <paramref name="hex"/> if all six corners project onto screen.</summary>
    public static void Draw(OverlayFrame frame, HexCoord hex, Color color, float width, float radiusScale = 0.92f)
    {
        Vector3 center = frame.Space.FloorOf(hex);
        float radius = BoardGeometry.HexRadius * radiusScale;
        var points = new Vector2[Sides + 1];

        for (int i = 0; i < Sides; i++)
        {
            float angle = ((60.0f * i) - 30.0f) * (MathF.PI / 180.0f);
            var corner = new Vector3(center.X + (radius * MathF.Cos(angle)), center.Y + 0.03f, center.Z + (radius * MathF.Sin(angle)));
            if (!frame.TryProject(corner, out points[i]))
            {
                return;
            }
        }

        points[Sides] = points[0];
        frame.Canvas.DrawPolyline(points, color, width, antialiased: true);
    }
}
