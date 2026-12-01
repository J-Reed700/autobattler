using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The title's run configuration bar: a panel whose column holds the strip of the next run's settings (with rules
/// between them) and, under it, the launch row.
/// </summary>
internal sealed class RunConfigPanel
{
    /// <summary>Builds the panel, with an empty strip, into the title's <paramref name="page"/>.</summary>
    public RunConfigPanel(VBoxContainer page)
    {
        ArgumentNullException.ThrowIfNull(page);

        // Run Configuration & Launch Bar
        var configPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        configPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                AstralPalette.SurfaceBase,
                AstralPalette.Hairline,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 14));
        page.AddChild(configPanel);

        var configMargin = new MarginContainer();
        configMargin.AddThemeConstantOverride("margin_left", 22);
        configMargin.AddThemeConstantOverride("margin_right", 22);
        configMargin.AddThemeConstantOverride("margin_top", 16);
        configMargin.AddThemeConstantOverride("margin_bottom", 16);
        configPanel.AddChild(configMargin);

        Column = new VBoxContainer();
        Column.AddThemeConstantOverride("separation", 14);
        configMargin.AddChild(Column);

        // 3-Column Horizontal Strip: COMBAT PROTOCOL | SECTOR SEED | BREACH DEPTH
        Strip = new HBoxContainer();
        Strip.AddThemeConstantOverride("separation", 18);
        Column.AddChild(Strip);
    }

    /// <summary>The panel's column: the strip, then whatever goes under it.</summary>
    public VBoxContainer Column { get; }

    /// <summary>The strip the run's settings stand side by side in.</summary>
    public HBoxContainer Strip { get; }

    /// <summary>Adds a rule to the strip, between the setting before it and the one after.</summary>
    public void AddRule()
    {
        ColorRect rule = AstralUiKit.CreateVerticalRule(64.0f);
        rule.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        Strip.AddChild(rule);
    }
}
