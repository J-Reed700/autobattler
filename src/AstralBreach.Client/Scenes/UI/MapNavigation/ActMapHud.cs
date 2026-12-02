using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// The act map's header bar, under a strip of the act's accent: the act, the commander, the hull, Salvage, floor and
/// breach readouts, the relics, and the mode, deck and menu buttons, in one row with a rule between each group.
/// </summary>
internal sealed class ActMapHud
{
    /// <summary>The height of the thin vertical rule the bar sets between its groups of readouts.</summary>
    internal const float RuleHeight = 26f;

    private readonly ColorRect _accentStrip;
    private readonly ActHeaderColumn _act;
    private readonly CommanderBadge _commander;
    private readonly RunTelemetry _telemetry;
    private readonly RelicChipStrip _relics;
    private readonly CommandButtons _buttons;

    /// <summary>Builds the bar at the top of <paramref name="column"/>, its buttons raising <paramref name="signals"/>.</summary>
    public ActMapHud(ArtLibrary art, VBoxContainer column, ActMapSignals signals)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(signals);
        VBoxContainer stack = AddBar(column);
        _accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.PlayerAccent, 2f);
        stack.AddChild(_accentStrip);

        HBoxContainer row = AddRow(stack);
        _act = new ActHeaderColumn(row);
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        _commander = new CommanderBadge(art, row);
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        _telemetry = new RunTelemetry(row);
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        _relics = new RelicChipStrip(row);
        row.AddChild(AstralUiKit.CreateVerticalRule(RuleHeight));
        _buttons = new CommandButtons(row, signals);
    }

    /// <summary>Shows <paramref name="hud"/>, the strip taking its act's accent.</summary>
    public void Show(HudModel hud)
    {
        ArgumentNullException.ThrowIfNull(hud);
        Color accent = StarChartTheme.GetActAccent(hud.Act.ActNumber);
        _accentStrip.Color = accent;
        _act.Show(hud.Act, accent);
        _commander.Show(hud.Commander);
        _telemetry.Show(hud.Telemetry);
        _buttons.Show(hud.Buttons);
        _relics.Show(hud.Relics);
    }

    // The bar and the stack inside it, which holds the accent strip over the row.
    private static VBoxContainer AddBar(VBoxContainer column)
    {
        var bar = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0f, 62f),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        bar.AddThemeStyleboxOverride("panel", CommandBarStyle());
        column.AddChild(bar);

        var stack = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        stack.AddThemeConstantOverride("separation", 0);
        bar.AddChild(stack);
        return stack;
    }

    private static HBoxContainer AddRow(VBoxContainer stack)
    {
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 16);
        margin.AddThemeConstantOverride("margin_right", 16);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        stack.AddChild(margin);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeConstantOverride("separation", 12);
        margin.AddChild(row);
        return row;
    }

    private static StyleBoxFlat CommandBarStyle() => new()
    {
        BgColor = AstralPalette.SurfaceBase, BorderColor = AstralPalette.Hairline, BorderWidthBottom = 1,
        ShadowColor = ActMapPalette.HeaderShadow, ShadowSize = 8, ShadowOffset = new Vector2(0f, 2f),
        AntiAliasing = true, AntiAliasingSize = 1.0f
    };
}
