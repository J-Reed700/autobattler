using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Overlay;

/// <summary>A unit's segmented HP, inline shield and mana bars on a dark plate, with incoming Command-phase damage preview.</summary>
internal static class VitalBars
{
    private const float Width = 68.0f;
    private const float HpHeight = 8.5f;
    private const float ManaHeight = 4.0f;

    // How far under the HP bar the mana bar starts.
    private const float ManaGap = 2.5f;

    // The plate reaches this far past the bars on the sides, above them (enclosing the HP label) and below them.
    private const float PlatePadding = 2.0f;
    private const float PlateTopPadding = 13.0f;
    private const float PlateBottomPadding = 3.0f;
    private const float PlateBorderWidth = 1.0f;

    // The bars hang this far above the anchor they are centred under.
    private const float BarsRise = 4.0f;

    // The HP figure sits this far above the bars, at this font size.
    private const float LabelRise = 4.5f;
    private const int LabelFontSize = 10;

    // Boss phase notch width and incoming damage cap strip height.
    private const float PhaseNotchWidth = 2.0f;
    private const float IncomingCapHeight = 2.0f;

    // Lethal warning badge placed immediately right of the bars.
    private const float LethalBadgeGap = 5.0f;
    private const float LethalBadgeWidth = 30.0f;
    private const float LethalBadgeHeight = 13.0f;
    private const float LethalBadgeRise = 2.0f;
    private const float LethalBadgeTextDrop = 10.5f;
    private const int LethalBadgeFontSize = 8;

    private const int LowScaleCeiling = 250;
    private const int MediumScaleCeiling = 600;
    private const int LowScaleStep = 25;
    private const int MediumScaleStep = 50;
    private const int HighScaleStep = 100;

    /// <summary>The dark plate behind <paramref name="unit"/>'s bars when they are centred under <paramref name="anchor"/>.</summary>
    public static Rect2 Plate(UnitSnapshot unit, Vector2 anchor) => new(
        BarsOrigin(anchor) + new Vector2(-PlatePadding, -PlateTopPadding),
        new Vector2(Width + (2.0f * PlatePadding), PlateTopPadding + BarsHeight(unit) + PlateBottomPadding));

    /// <summary>The HP tick increment used to segment a bar whose total capacity is <paramref name="scaleMax"/>.</summary>
    internal static int SegmentStep(int scaleMax) =>
        scaleMax <= LowScaleCeiling ? LowScaleStep
        : scaleMax <= MediumScaleCeiling ? MediumScaleStep
        : HighScaleStep;

    /// <summary>Paints <paramref name="unit"/>'s bars centred under <paramref name="anchor"/>, highlighting <paramref name="incomingDamage"/>.</summary>
    public static void Paint(OverlayFrame frame, UnitSnapshot unit, Vector2 anchor, int incomingDamage)
    {
        Vector2 origin = BarsOrigin(anchor);
        Rect2 plate = Plate(unit, anchor);

        frame.Canvas.DrawRect(plate, BoardPalette.TelemetryPlate);
        frame.Canvas.DrawRect(plate, BoardPalette.TelemetryPlateBorder, false, PlateBorderWidth);

        PaintHpAndShield(frame, unit, origin, incomingDamage);

        if (HasMana(unit))
        {
            Vector2 manaOrigin = origin + new Vector2(0.0f, HpHeight + ManaGap);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width, ManaHeight)), BoardPalette.TelemetryTrack);
            float manaRatio = UnitVitals.ManaRatio(unit);
            frame.Canvas.DrawRect(new Rect2(manaOrigin, new Vector2(Width * manaRatio, ManaHeight)), AstralPalette.ManaBlue);
        }
    }

    private static bool HasMana(UnitSnapshot unit) => unit.Stats.MaxMana > 0;

    private static float BarsHeight(UnitSnapshot unit) => HasMana(unit) ? HpHeight + ManaGap + ManaHeight : HpHeight;

    private static Vector2 BarsOrigin(Vector2 anchor) => anchor + new Vector2(-Width * 0.5f, -BarsRise);

    private static void PaintHpAndShield(OverlayFrame frame, UnitSnapshot unit, Vector2 origin, int incomingDamage)
    {
        int hp = unit.Condition.CurrentHp;
        int shield = unit.Condition.Shield;
        int effective = hp + shield;
        int scaleMax = Math.Max(unit.Stats.MaxHp, effective);

        frame.Canvas.DrawRect(new Rect2(origin, new Vector2(Width, HpHeight)), BoardPalette.TelemetryTrack);
        if (scaleMax > 0)
        {
            PaintHpFill(frame, unit, origin, scaleMax, incomingDamage);
        }

        string hpLabel = shield > 0 ? $"{hp}+{shield}" : $"{hp}";
        ShadowedText.Draw(frame, origin + new Vector2(0.0f, -LabelRise), hpLabel, Width, LabelFontSize, Colors.White, Colors.Black);
    }

    private static void PaintHpFill(
        OverlayFrame frame,
        UnitSnapshot unit,
        Vector2 origin,
        int scaleMax,
        int incomingDamage)
    {
        int hp = unit.Condition.CurrentHp;
        int shield = unit.Condition.Shield;
        float hpW = Width * (hp / (float)scaleMax);
        float shieldW = Width * (shield / (float)scaleMax);
        if (hpW > 0.0f)
        {
            Color hpColor = unit.Faction switch
            {
                Faction.Player => AstralPalette.HpGreen,
                Faction.Enemy => AstralPalette.HpRed,
                _ => throw new ArgumentOutOfRangeException(nameof(unit), unit.Faction, "Unsupported faction.")
            };
            frame.Canvas.DrawRect(new Rect2(origin, new Vector2(hpW, HpHeight)), hpColor);
        }

        if (unit.Condition.BossPhase is { Thresholds.Count: > 0 } phase && unit.Stats.MaxHp > 0)
        {
            PaintPhaseNotches(frame, unit, origin, scaleMax, phase);
        }

        if (shieldW > 0.0f)
        {
            frame.Canvas.DrawRect(new Rect2(origin + new Vector2(hpW, 0.0f), new Vector2(shieldW, HpHeight)), AstralPalette.ShieldCyan);
        }

        int effective = hp + shield;
        if (incomingDamage > 0 && effective > 0)
        {
            PaintIncomingDamage(frame, origin, hpW + shieldW, effective, scaleMax, incomingDamage);
        }

        PaintSegmentTicks(frame, origin, scaleMax);
    }

    private static void PaintPhaseNotches(
        OverlayFrame frame,
        UnitSnapshot unit,
        Vector2 origin,
        int scaleMax,
        BossPhaseSnapshot phase)
    {
        for (int i = 0; i < phase.Thresholds.Count; i++)
        {
            double threshold = phase.Thresholds[i];
            float notchX = origin.X + (Width * ((unit.Stats.MaxHp * (float)threshold) / scaleMax)) - (PhaseNotchWidth * 0.5f);
            Color notchColor = i >= phase.PhaseNumber - 1 ? AstralPalette.Gold : BoardPalette.TelemetryPlate;
            frame.Canvas.DrawRect(new Rect2(new Vector2(notchX, origin.Y), new Vector2(PhaseNotchWidth, HpHeight)), notchColor);
        }
    }

    private static void PaintIncomingDamage(
        OverlayFrame frame,
        Vector2 origin,
        float fillRight,
        int effective,
        int scaleMax,
        int incomingDamage)
    {
        int loss = Math.Min(incomingDamage, effective);
        float lossW = Width * (loss / (float)scaleMax);
        float pulse = 0.62f + (0.28f * Mathf.Sin(frame.AnimTime * 6.0f));
        var lossRect = new Rect2(origin + new Vector2(fillRight - lossW, 0.0f), new Vector2(lossW, HpHeight));
        Color fill = BoardPalette.IncomingDamageFill;
        frame.Canvas.DrawRect(lossRect, AstralPalette.WithAlpha(fill, pulse));
        frame.Canvas.DrawRect(new Rect2(lossRect.Position, new Vector2(lossW, IncomingCapHeight)), BoardPalette.IncomingDamageCap);

        if (incomingDamage < effective)
        {
            return;
        }

        var badge = new Rect2(origin + new Vector2(Width + LethalBadgeGap, -LethalBadgeRise), new Vector2(LethalBadgeWidth, LethalBadgeHeight));
        frame.Canvas.DrawRect(badge, BoardPalette.LethalBadgeFill);
        frame.Canvas.DrawRect(badge, BoardPalette.LethalBadgeBorder, false, 1.0f);
        frame.Canvas.DrawString(
            frame.Font,
            badge.Position + new Vector2(0.0f, LethalBadgeTextDrop),
            BoardOverlayText.Lethal,
            HorizontalAlignment.Center,
            LethalBadgeWidth,
            LethalBadgeFontSize,
            BoardPalette.LethalBadgeText);
    }

    private static void PaintSegmentTicks(OverlayFrame frame, Vector2 origin, int scaleMax)
    {
        int step = SegmentStep(scaleMax);
        for (int mark = step; mark < scaleMax; mark += step)
        {
            float x = origin.X + (Width * (mark / (float)scaleMax));
            bool major = mark % (step * 2) == 0;
            frame.Canvas.DrawLine(
                new Vector2(x, origin.Y),
                new Vector2(x, origin.Y + HpHeight),
                major ? BoardPalette.SegmentTickMajor : BoardPalette.SegmentTickMinor,
                major ? 1.4f : 1.0f,
                false);
        }
    }
}
