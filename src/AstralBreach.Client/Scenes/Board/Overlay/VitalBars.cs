using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A unit's HP, shield and mana bars on a dark plate, with its HP spelled out.</summary>
internal static class VitalBars
{
    private const float Width = 60.0f;
    private const float HpHeight = 7.0f;
    private const float ManaHeight = 4.0f;

    /// <summary>Paints <paramref name="unit"/>'s bars centred under <paramref name="anchor"/>.</summary>
    public static void Paint(OverlayFrame frame, UnitSnapshot unit, Vector2 anchor)
    {
        Vector2 origin = anchor + new Vector2(-Width * 0.5f, -4.0f);

        // Backdrop plate
        frame.Canvas.DrawRect(new Rect2(origin + new Vector2(-2.0f, -3.0f), new Vector2(Width + 4.0f, unit.Stats.MaxMana > 0 ? 20.0f : 14.0f)), BoardPalette.TelemetryPlate);

        PaintHp(frame, unit, origin);

        // Mana Track + Fill
        if (unit.Stats.MaxMana > 0)
        {
            Vector2 manaOrigin = origin + new Vector2(0.0f, HpHeight + 2.0f);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width, ManaHeight)), BoardPalette.TelemetryTrack);
            float manaRatio = Mathf.Clamp((float)(unit.Condition.Mana / unit.Stats.MaxMana), 0.0f, 1.0f);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width * manaRatio, ManaHeight)), AstralPalette.ManaBlue);
        }
    }

    private static void PaintHp(OverlayFrame frame, UnitSnapshot unit, Vector2 origin)
    {
        // HP Track + Fill
        frame.Canvas.DrawRect(new Rect2(origin, new Vector2(Width, HpHeight)), BoardPalette.TelemetryTrack);
        float hpRatio = unit.Stats.MaxHp > 0 ? Mathf.Clamp((float)unit.Condition.CurrentHp / unit.Stats.MaxHp, 0.0f, 1.0f) : 0.0f;
        Color hpColor = unit.Faction == Faction.Player ? AstralPalette.HpGreen : AstralPalette.HpRed;
        frame.Canvas.DrawRect(new Rect2(origin, new Vector2(Width * hpRatio, HpHeight)), hpColor);

        // Shield cyan overlay strip
        if (unit.Condition.Shield > 0 && unit.Stats.MaxHp > 0)
        {
            float shieldRatio = Mathf.Clamp((float)unit.Condition.Shield / unit.Stats.MaxHp, 0.0f, 1.0f);
            frame.Canvas.DrawRect(new Rect2(origin + new Vector2(0.0f, -2.5f), new Vector2(Width * shieldRatio, 2.5f)), AstralPalette.ShieldCyan);
        }

        // Crisp numeric HP
        string hpLabel = unit.Condition.Shield > 0 ? $"{unit.Condition.CurrentHp}+{unit.Condition.Shield}" : $"{unit.Condition.CurrentHp}";
        frame.Canvas.DrawString(frame.Font, origin + new Vector2(1.0f, -3.0f), hpLabel, HorizontalAlignment.Center, Width, 9, Colors.Black);
        frame.Canvas.DrawString(frame.Font, origin + new Vector2(0.0f, -4.0f), hpLabel, HorizontalAlignment.Center, Width, 9, Colors.White);
    }
}
