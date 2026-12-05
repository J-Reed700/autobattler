using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A pulsing badge over each hex a breach will open on, naming the pulse it spawns at.</summary>
internal sealed class BreachBadgeLayer : IOverlayLayer
{
    private const float Width = 76.0f;
    private const float Height = 18.0f;

    // The badge is centred on its anchor, and rises this far above it.
    private const float Rise = 10.0f;

    // How far below the badge's top its text sits.
    private const float TextDrop = 13.0f;

    // A badge over a unit's hex is moved this far down the screen.
    private const float OccupiedDrop = 18.0f;

    public void Paint(OverlayFrame frame)
    {
        float pulse = 0.65f + (0.35f * Mathf.Sin(frame.AnimTime * 4.5f));
        Color fg = new(AstralPalette.BreachWarning.R, AstralPalette.BreachWarning.G, AstralPalette.BreachWarning.B, 0.72f + (0.28f * pulse));

        foreach (PendingBreachSnapshot breach in frame.Snapshot.Forecast.UpcomingBreaches)
        {
            bool occupied = frame.Snapshot.Battlefield.UnitAt(breach.Position) is not null;
            Vector3 world = occupied
                ? HexToWorld3D(breach.Position) + new Vector3(0.0f, HexTopY + 0.02f, 0.90f)
                : Above(HexToWorld3D(breach.Position), HexTopY + 0.08f);
            if (!frame.TryProject(world, out Vector2 pt))
            {
                continue;
            }

            if (occupied)
            {
                pt += new Vector2(0.0f, OccupiedDrop);
            }

            var badgeRect = new Rect2(pt + new Vector2(-Width * 0.5f, -Rise), new Vector2(Width, Height));
            frame.Canvas.DrawRect(badgeRect, BoardPalette.BreachBadgeFill);
            frame.Canvas.DrawRect(badgeRect, fg, false, 1.5f);
            frame.Canvas.DrawString(frame.Font, badgeRect.Position + new Vector2(0.0f, TextDrop), BoardOverlayText.ForBreach(breach.SpawnPulse), HorizontalAlignment.Center, Width, 10, fg);
        }
    }
}
