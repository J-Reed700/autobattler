using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The configuration strip's breach depth: a stepper (- and + around a badge naming the depth) over the depth's rules.
/// </summary>
internal sealed class BreachDepthColumn
{
    private readonly Button _shallower;
    private readonly Button _deeper;
    private readonly PanelContainer _badgePanel;
    private readonly Label _badge;
    private readonly GlossaryRichText _summary;

    /// <summary>Builds the column into the configuration <paramref name="strip"/>; - and + call <paramref name="adjust"/> with -1 and 1.</summary>
    public BreachDepthColumn(HBoxContainer strip, Action<int> adjust)
    {
        ArgumentNullException.ThrowIfNull(strip);
        ArgumentNullException.ThrowIfNull(adjust);

        // Column 3: Breach Depth Stepper (0-5)
        var depthCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        depthCol.AddThemeConstantOverride("separation", 8);
        strip.AddChild(depthCol);

        var depthTitle = new Label { Text = "BREACH DEPTH" };
        AstralUiKit.StyleEyebrowLabel(depthTitle, AstralPalette.TextDim, fontSize: 10);
        depthCol.AddChild(depthTitle);

        var depthStepperRow = new HBoxContainer();
        depthStepperRow.AddThemeConstantOverride("separation", 6);
        depthCol.AddChild(depthStepperRow);

        _shallower = AddStepButton(depthStepperRow, "-", () => adjust(-1));
        _badgePanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            CustomMinimumSize = new Vector2(180.0f, 36.0f),
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        depthStepperRow.AddChild(_badgePanel);
        _badge = AddBadgeLabel(_badgePanel);
        _deeper = AddStepButton(depthStepperRow, "+", () => adjust(1));

        _summary = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        depthCol.AddChild(_summary);
    }

    /// <summary>Shows the picked depth: the stepper's buttons, the badge colored for how deep it reads, and its rules.</summary>
    public void Show(BreachDepthModel depth)
    {
        ArgumentNullException.ThrowIfNull(depth);
        _shallower.Disabled = !depth.CanGoShallower;
        _deeper.Disabled = !depth.CanGoDeeper;
        _badgePanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(Border(depth.Tier), cornerRadius: 2));
        _badge.Text = depth.Badge;
        AstralUiKit.StyleMonoLabel(_badge, fontSize: 12, color: TextColor(depth.Tier), bold: true, letterSpacing: 1);
        _summary.SetGlossaryText(depth.Summary, fontSize: 12, baseColor: AstralPalette.TextSecondary);
    }

    private static Button AddStepButton(HBoxContainer row, string text, Action pressed)
    {
        Button button = AstralUiKit.CreateGhostButton(text, 36, 14);
        button.CustomMinimumSize = new Vector2(36.0f, 36.0f);
        button.Pressed += pressed;
        row.AddChild(button);
        return button;
    }

    private static Label AddBadgeLabel(PanelContainer badgePanel)
    {
        var depthBadgeMargin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        depthBadgeMargin.AddThemeConstantOverride("margin_left", 10);
        depthBadgeMargin.AddThemeConstantOverride("margin_right", 10);
        depthBadgeMargin.AddThemeConstantOverride("margin_top", 4);
        depthBadgeMargin.AddThemeConstantOverride("margin_bottom", 4);
        badgePanel.AddChild(depthBadgeMargin);

        var badge = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        depthBadgeMargin.AddChild(badge);
        return badge;
    }

    private static Color Border(BreachDepthTier tier) => tier switch
    {
        BreachDepthTier.Surface => AstralPalette.Hairline,
        BreachDepthTier.Breached => TitlePalette.BreachedDepthBorder,
        BreachDepthTier.Deepest => TitlePalette.DeepestDepthBorder,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Not a breach depth tier."),
    };

    private static Color TextColor(BreachDepthTier tier) => tier switch
    {
        BreachDepthTier.Surface => AstralPalette.TextPrimary,
        BreachDepthTier.Breached => AstralPalette.AccentBrass,
        BreachDepthTier.Deepest => AstralPalette.EnemyAccent,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Not a breach depth tier."),
    };
}
