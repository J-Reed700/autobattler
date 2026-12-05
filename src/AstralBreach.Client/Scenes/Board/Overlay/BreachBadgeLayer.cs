using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A pulsing badge over each hex a breach will open on, naming the pulse it spawns at.</summary>
internal sealed class BreachBadgeLayer : IOverlayLayer
{
    public void Paint(OverlayFrame frame)
    {
        float pulse = 0.65f + (0.35f * Mathf.Sin(frame.AnimTime * 4.5f));
        Color fg = new(AstralPalette.BreachWarning.R, AstralPalette.BreachWarning.G, AstralPalette.BreachWarning.B, 0.72f + (0.28f * pulse));

        foreach (PendingBreachSnapshot breach in frame.Snapshot.Forecast.UpcomingBreaches)
        {
            bool occupied = IsOccupied(frame.Snapshot, breach.Position);
            Vector3 world = occupied
                ? HexToWorld3D(breach.Position) + new Vector3(0.0f, HexTopY + 0.02f, 0.90f)
                : Above(HexToWorld3D(breach.Position), HexTopY + 0.08f);
            if (!frame.TryProject(world, out Vector2 pt))
            {
                continue;
            }

            if (occupied)
            {
                pt += new Vector2(0.0f, 18.0f);
            }

            var badgeRect = new Rect2(pt + new Vector2(-38.0f, -10.0f), new Vector2(76.0f, 18.0f));
            frame.Canvas.DrawRect(badgeRect, BoardPalette.BreachBadgeFill);
            frame.Canvas.DrawRect(badgeRect, fg, false, 1.5f);
            frame.Canvas.DrawString(frame.Font, pt + new Vector2(-38.0f, 3.0f), $"BREACH P{breach.SpawnPulse}", HorizontalAlignment.Center, 76.0f, 10, fg);
        }
    }

    private static bool IsOccupied(BattleSnapshot snapshot, HexCoord position)
    {
        foreach (UnitSnapshot unit in snapshot.Battlefield.Units)
        {
            if (unit.Position == position)
            {
                return true;
            }
        }

        return false;
    }
}
