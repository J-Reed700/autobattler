using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// A pulsing badge over each hex a breach will open on, naming the pulse it spawns at. Over an open hex it floats above
/// the hex; over a unit's hex it hangs under the unit's bars, clear of them.
/// </summary>
internal sealed class BreachBadgeLayer : IOverlayLayer
{
    private const float Width = 76.0f;
    private const float Height = 18.0f;

    // Over an open hex the badge is centred on its anchor, and rises this far above it.
    private const float Rise = 10.0f;

    // How far below the badge's top its text sits.
    private const float TextDrop = 13.0f;

    // How far under a unit's bar plate the badge hangs.
    private const float GapBelowPlate = 4.0f;

    private readonly StandeeRoster _roster;

    public BreachBadgeLayer(StandeeRoster roster)
    {
        _roster = roster;
    }

    public void Paint(OverlayFrame frame)
    {
        float pulse = 0.65f + (0.35f * Mathf.Sin(frame.AnimTime * 4.5f));
        Color fg = new(AstralPalette.BreachWarning.R, AstralPalette.BreachWarning.G, AstralPalette.BreachWarning.B, 0.72f + (0.28f * pulse));

        foreach (PendingBreachSnapshot breach in frame.Snapshot.Forecast.UpcomingBreaches)
        {
            if (BadgeRect(frame, breach) is { } badge)
            {
                frame.Canvas.DrawRect(badge, BoardPalette.BreachBadgeFill);
                frame.Canvas.DrawRect(badge, fg, false, 1.5f);
                frame.Canvas.DrawString(frame.Font, badge.Position + new Vector2(0.0f, TextDrop), BoardOverlayText.ForBreach(breach.SpawnPulse), HorizontalAlignment.Center, Width, 10, fg);
            }
        }
    }

    /// <summary>The badge that hangs under a bar plate that fills <paramref name="plate"/>, centred under it.</summary>
    internal static Rect2 BelowPlate(Rect2 plate) =>
        new(new Vector2(plate.GetCenter().X - (Width * 0.5f), plate.End.Y + GapBelowPlate), new Vector2(Width, Height));

    // Null while the badge's spot is off screen.
    private Rect2? BadgeRect(OverlayFrame frame, PendingBreachSnapshot breach)
    {
        if (frame.Snapshot.Battlefield.UnitAt(breach.Position) is { } unit)
        {
            return UnitHudAnchors.TryProjectBars(frame, _roster.StandeeOf(unit.Id), out Vector2 bars)
                ? BelowPlate(VitalBars.Plate(unit, bars))
                : null;
        }

        return frame.TryProject(Above(frame.Space.HexToWorld3D(breach.Position), HexTopY + 0.08f), out Vector2 pt)
            ? new Rect2(pt + new Vector2(-Width * 0.5f, -Rise), new Vector2(Width, Height))
            : null;
    }
}
