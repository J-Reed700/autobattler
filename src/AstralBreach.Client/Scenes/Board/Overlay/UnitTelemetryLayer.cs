using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Standees;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>
/// Over each standee, its unit's tier stars and status chips; at its base, the unit's HP, shield and mana bars.
/// </summary>
internal sealed class UnitTelemetryLayer : IOverlayLayer
{
    private readonly StandeeRoster _roster;

    public UnitTelemetryLayer(StandeeRoster roster)
    {
        _roster = roster;
    }

    public void Paint(OverlayFrame frame)
    {
        // The roster shows every unit of the bound snapshot, so each has a standee.
        foreach (UnitSnapshot unit in frame.Snapshot.Battlefield.Units)
        {
            UnitStandee3D standee = _roster.StandeeOf(unit.Id);

            // Tier stars & Status chips above standee head
            if (frame.TryProject(Above(standee.HeadWorldPosition, 0.10f), out Vector2 headPx))
            {
                PaintTierStars(frame, unit, headPx);
                StatusChipRow.Paint(frame, unit, headPx + new Vector2(0.0f, unit.Loadout.Stage.IsPromoted() ? -32.0f : -12.0f));
            }

            // HP / Shield / Mana bars anchored at base of pedestal
            if (frame.TryProject(standee.GlobalPosition + new Vector3(0.0f, 0.02f, 0.62f), out Vector2 barPx))
            {
                VitalBars.Paint(frame, unit, barPx);
            }
        }
    }

    private static void PaintTierStars(OverlayFrame frame, UnitSnapshot unit, Vector2 headPx)
    {
        if (!unit.Loadout.Stage.IsPromoted())
        {
            return;
        }

        bool isApex = unit.Loadout.Stage.HasReachedApex();
        string stars = new('★', unit.Loadout.Stage.Stars());
        Color starColor = isApex ? AstralPalette.TierApexGold : AstralPalette.ForgeMoltenGold;
        float pillW = isApex ? 48.0f : 34.0f;
        var starRect = new Rect2(headPx + new Vector2(-pillW * 0.5f, -26.0f), new Vector2(pillW, 16.0f));
        if (isApex)
        {
            float glowAlpha = 0.24f + (0.14f * Mathf.Sin(frame.AnimTime * 4.5f));
            frame.Canvas.DrawRect(starRect.Grow(2.0f), new Color(starColor.R, starColor.G, starColor.B, glowAlpha));
        }

        frame.Canvas.DrawRect(starRect, BoardPalette.TierStarsFill);
        frame.Canvas.DrawRect(starRect, starColor, false, isApex ? 1.6f : 1.1f);
        frame.Canvas.DrawString(frame.Font, headPx + new Vector2(-pillW * 0.5f, -13.0f), stars, HorizontalAlignment.Center, pillW, isApex ? 14 : 13, starColor);
    }
}
