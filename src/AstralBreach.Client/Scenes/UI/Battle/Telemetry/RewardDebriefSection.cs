using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Telemetry;

/// <summary>
/// Post-battle MVP, Top Enabler, and Turning Point debrief card rendered inside the Breach Spoils modal, with a
/// one-click toggle to expand the full tabbed causal recount and pulse sparkline.
/// </summary>
internal static class RewardDebriefSection
{
    public static void AddTo(VBoxContainer content, BattleTelemetrySnapshot telemetry)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(telemetry);

        BattleDebriefModel debrief = RecountMapper.MapDebrief(telemetry);
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        panel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(
            AstralPalette.SurfaceInset,
            AstralPalette.HairlineStrong,
            cornerRadius: 3,
            borderWidth: 1,
            shadowSize: 0));
        content.AddChild(panel);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 12);
        margin.AddThemeConstantOverride("margin_right", 12);
        margin.AddThemeConstantOverride("margin_top", 8);
        margin.AddThemeConstantOverride("margin_bottom", 8);
        panel.AddChild(margin);

        var vbox = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 5);
        margin.AddChild(vbox);

        AddHeaderAndLines(vbox, debrief, telemetry);
    }

    private static void AddHeaderAndLines(VBoxContainer vbox, BattleDebriefModel debrief, BattleTelemetrySnapshot telemetry)
    {
        var topRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        vbox.AddChild(topRow);

        var heading = new Label
        {
            Text = RecountText.DebriefHeading,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        AstralUiKit.StyleEyebrowLabel(heading, AstralPalette.ShieldCyan, fontSize: 10);
        topRow.AddChild(heading);

        var detailsHost = new VBoxContainer { Visible = false, MouseFilter = Control.MouseFilterEnum.Pass };
        Button toggle = AstralUiKit.CreateGhostButton(RecountText.ToggleLabel(expanded: false), minHeight: 24.0f, fontSize: 9);
        toggle.Pressed += () =>
        {
            detailsHost.Visible = !detailsHost.Visible;
            toggle.Text = RecountText.ToggleLabel(detailsHost.Visible);
        };
        topRow.AddChild(toggle);

        AddOptionalLine(vbox, debrief.MvpHeadline, AstralPalette.TierApexGold, bold: true);
        AddOptionalLine(vbox, debrief.TopEnablerHeadline, AstralPalette.ShieldCyan, bold: false);
        AddOptionalLine(vbox, debrief.TurningPointCaption, AstralPalette.TextPrimary, bold: false);
        AddOptionalLine(vbox, debrief.TotalsCaption, AstralPalette.TextDim, bold: false);

        var board = new RecountBoardView(detailsHost);
        board.Show(telemetry);
        vbox.AddChild(detailsHost);
    }

    private static void AddOptionalLine(VBoxContainer vbox, string? text, Color color, bool bold)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var label = new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(label, 10, color, bold: bold);
        vbox.AddChild(label);
    }
}
