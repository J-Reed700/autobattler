using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Collapsible live Astral Recount drawer docked over the battle screen (toggled by Tab). Hidden by default so the
/// battlefield stays uncluttered; updates live on every battle tick while open.
/// </summary>
internal sealed class BattleRecountDrawer
{
    private const float DrawerWidth = 376.0f;

    private readonly PanelContainer _panel;
    private readonly RecountBoardView _board;

    public BattleRecountDrawer(Control screen)
    {
        _panel = BuildPanel(screen);
        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 10);
        margin.AddThemeConstantOverride("margin_bottom", 10);
        _panel.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 8);
        margin.AddChild(vbox);

        AddTitleBar(vbox);
        _board = new RecountBoardView(vbox);
    }

    private static PanelContainer BuildPanel(Control screen)
    {
        var panel = new PanelContainer
        {
            Name = "BattleRecountDrawer",
            Visible = false,
            ZIndex = 40,
            CustomMinimumSize = new Vector2(DrawerWidth, 0.0f),
            MouseFilter = Control.MouseFilterEnum.Stop
        };
        panel.SetAnchor(Side.Left, 1.0f);
        panel.SetAnchor(Side.Right, 1.0f);
        panel.SetAnchor(Side.Top, 0.0f);
        panel.SetAnchor(Side.Bottom, 0.0f);
        panel.OffsetLeft = -(DrawerWidth + BattleLayout.RightDockWidth + 12.0f);
        panel.OffsetRight = -(BattleLayout.RightDockWidth + 12.0f);
        panel.OffsetTop = BattleLayout.TopBarHeight + 14.0f;
        panel.OffsetBottom = BattleLayout.TopBarHeight + 370.0f;
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(
            new Color(AstralPalette.SurfaceBase.R, AstralPalette.SurfaceBase.G, AstralPalette.SurfaceBase.B, 0.96f),
            AstralPalette.ShieldCyan,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 16));
        screen.AddChild(panel);
        return panel;
    }

    public bool IsOpen => _panel.Visible;

    public void Toggle() => _panel.Visible = !_panel.Visible;

    public void Close() => _panel.Visible = false;

    public void Show(BattleTelemetrySnapshot snapshot) => _board.Show(snapshot);

    private void AddTitleBar(VBoxContainer parent)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        parent.AddChild(row);

        var title = new Label
        {
            Text = RecountText.DrawerTitle,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleEyebrowLabel(title, AstralPalette.ShieldCyan, fontSize: 10);
        row.AddChild(title);

        Button close = AstralUiKit.CreateGhostButton(RecountText.CloseLabel, minHeight: 22.0f, fontSize: 9);
        close.Pressed += Close;
        row.AddChild(close);
    }
}
