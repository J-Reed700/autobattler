using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The compact act readiness strip: the commander's hull, the run's Salvage, the deck's size and the breach depth.</summary>
internal sealed class ReadinessStrip
{
    private readonly HBoxContainer _strip;

    /// <summary>Builds the strip's tray into <paramref name="rootCol"/>, empty until shown.</summary>
    public ReadinessStrip(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Compact Act Readiness Strip
        var readinessTray = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        readinessTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        rootCol.AddChild(readinessTray);

        var readinessMargin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        readinessMargin.AddThemeConstantOverride("margin_left", 20);
        readinessMargin.AddThemeConstantOverride("margin_right", 20);
        readinessMargin.AddThemeConstantOverride("margin_top", 12);
        readinessMargin.AddThemeConstantOverride("margin_bottom", 12);
        readinessTray.AddChild(readinessMargin);

        _strip = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        _strip.AddThemeConstantOverride("separation", 20);
        readinessMargin.AddChild(_strip);
    }

    /// <summary>Shows <paramref name="readiness"/>.</summary>
    public void Show(TransitionReadinessModel readiness)
    {
        ArgumentNullException.ThrowIfNull(readiness);
        NodeChildren.Clear(_strip);

        _strip.AddChild(AstralUiKit.CreateTelemetryCell("COMMANDER HP", readiness.Hull, out _, ActTransitionPalette.Of(readiness.HullTone), valueFontSize: 13));
        _strip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        _strip.AddChild(AstralUiKit.CreateTelemetryCell("SALVAGE", readiness.Salvage, out _, AstralPalette.AccentBrass, valueFontSize: 13));
        _strip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        _strip.AddChild(AstralUiKit.CreateTelemetryCell("DECK SIZE", readiness.Deck, out _, AstralPalette.TextPrimary, valueFontSize: 13));
        _strip.AddChild(AstralUiKit.CreateVerticalRule(28f));

        _strip.AddChild(AstralUiKit.CreateTelemetryCell("BREACH DEPTH", readiness.Depth, out _, AstralPalette.TextSecondary, valueFontSize: 13));

        if (readiness.AwakenedBonusRelic is { } bonusRelic)
        {
            _strip.AddChild(AstralUiKit.CreateVerticalRule(28f));
            _strip.AddChild(AstralUiKit.CreateTelemetryCell(
                BossAwakeningText.AwakenedRelicTelemetryTitle, bonusRelic, out _, AstralPalette.TierApexGold, valueFontSize: 13));
        }
    }
}
