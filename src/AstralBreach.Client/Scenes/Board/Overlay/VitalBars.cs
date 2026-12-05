using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A unit's HP, shield and mana bars on a dark plate, with its HP spelled out.</summary>
internal static class VitalBars
{
    private const float Width = 64.0f;
    private const float HpHeight = 7.5f;
    private const float ManaHeight = 4.0f;

    // How far under the HP bar the mana bar starts, and how tall the shield strip over the HP bar is.
    private const float ManaGap = 2.0f;
    private const float ShieldHeight = 2.5f;

    // The plate reaches this far past the bars on the sides, above them and below them.
    private const float PlatePadding = 2.0f;
    private const float PlateTopPadding = 3.0f;
    private const float PlateBottomPadding = 3.5f;

    // The bars hang this far above the anchor they are centred under.
    private const float BarsRise = 4.0f;

    // The HP figure sits this far above the bars, at this font size.
    private const float LabelRise = 4.5f;
    private const int LabelFontSize = 10;

    // Width of each boss phase threshold notch along the HP bar.
    private const float PhaseNotchWidth = 2.0f;

    /// <summary>The dark plate behind <paramref name="unit"/>'s bars when they are centred under <paramref name="anchor"/>.</summary>
    public static Rect2 Plate(UnitSnapshot unit, Vector2 anchor) => new(
        BarsOrigin(anchor) + new Vector2(-PlatePadding, -PlateTopPadding),
        new Vector2(Width + (2.0f * PlatePadding), PlateTopPadding + BarsHeight(unit) + PlateBottomPadding));

    /// <summary>Paints <paramref name="unit"/>'s bars centred under <paramref name="anchor"/>.</summary>
    public static void Paint(OverlayFrame frame, UnitSnapshot unit, Vector2 anchor)
    {
        Vector2 origin = BarsOrigin(anchor);

        // Backdrop plate
        frame.Canvas.DrawRect(Plate(unit, anchor), BoardPalette.TelemetryPlate);

        PaintHp(frame, unit, origin);

        // Mana Track + Fill
        if (HasMana(unit))
        {
            Vector2 manaOrigin = origin + new Vector2(0.0f, HpHeight + ManaGap);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width, ManaHeight)), BoardPalette.TelemetryTrack);
            float manaRatio = Mathf.Clamp((float)(unit.Condition.Mana / unit.Stats.MaxMana), 0.0f, 1.0f);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width * manaRatio, ManaHeight)), AstralPalette.ManaBlue);
        }
    }

    private static bool HasMana(UnitSnapshot unit) => unit.Stats.MaxMana > 0;

    private static float BarsHeight(UnitSnapshot unit) => HasMana(unit) ? HpHeight + ManaGap + ManaHeight : HpHeight;

    private static Vector2 BarsOrigin(Vector2 anchor) => anchor + new Vector2(-Width * 0.5f, -BarsRise);

    private static void PaintHp(OverlayFrame frame, UnitSnapshot unit, Vector2 origin)
    {
        // HP Track + Fill
        frame.Canvas.DrawRect(new Rect2(origin, new Vector2(Width, HpHeight)), BoardPalette.TelemetryTrack);
        float hpRatio = UnitVitals.HpRatio(unit);
        Color hpColor = unit.Faction == Faction.Player ? AstralPalette.HpGreen : AstralPalette.HpRed;
        frame.Canvas.DrawRect(new Rect2(origin, new Vector2(Width * hpRatio, HpHeight)), hpColor);

        if (unit.Condition.BossPhase is { Thresholds.Count: > 0 } phase)
        {
            PaintPhaseNotches(frame, origin, hpRatio, phase);
        }

        // Shield cyan overlay strip
        if (unit.Condition.Shield > 0 && unit.Stats.MaxHp > 0)
        {
            frame.Canvas.DrawRect(new Rect2(origin + new Vector2(0.0f, -ShieldHeight), new Vector2(Width * UnitVitals.ShieldRatio(unit), ShieldHeight)), AstralPalette.ShieldCyan);
        }

        // Crisp numeric HP
        string hpLabel = unit.Condition.Shield > 0 ? $"{unit.Condition.CurrentHp}+{unit.Condition.Shield}" : $"{unit.Condition.CurrentHp}";
        ShadowedText.Draw(frame, origin + new Vector2(0.0f, -LabelRise), hpLabel, Width, LabelFontSize, Colors.White, Colors.Black);
    }

    private static void PaintPhaseNotches(OverlayFrame frame, Vector2 origin, float hpRatio, BossPhaseSnapshot phase)
    {
        foreach (double threshold in phase.Thresholds)
        {
            float notchX = origin.X + (Width * Mathf.Clamp((float)threshold, 0.0f, 1.0f)) - (PhaseNotchWidth * 0.5f);
            Color notchColor = hpRatio > threshold ? AstralPalette.Gold : BoardPalette.TelemetryPlate;
            frame.Canvas.DrawRect(new Rect2(new Vector2(notchX, origin.Y), new Vector2(PhaseNotchWidth, HpHeight)), notchColor);
        }
    }
}
