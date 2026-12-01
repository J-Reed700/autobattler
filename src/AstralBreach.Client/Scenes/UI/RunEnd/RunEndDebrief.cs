using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// The debrief block: an inset tray with an accent strip down its side, holding a header, the account of the run and a
/// line under it.
/// </summary>
internal sealed class RunEndDebrief
{
    private readonly PanelContainer _debriefPanel;
    private readonly ColorRect _accentStrip;
    private readonly Label _header;
    private readonly GlossaryRichText _summary;
    private readonly GlossaryRichText _events;

    /// <summary>Builds the block into <paramref name="rootCol"/>, with a placeholder header until shown.</summary>
    public RunEndDebrief(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Post-Mortem / Victory Commendation Inset Block
        _debriefPanel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _debriefPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        rootCol.AddChild(_debriefPanel);

        var debriefShell = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        debriefShell.AddThemeConstantOverride("separation", 0);
        _debriefPanel.AddChild(debriefShell);

        _accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f, vertical: true);
        debriefShell.AddChild(_accentStrip);

        VBoxContainer debriefCol = AddColumn(debriefShell);
        _header = new Label { Text = "EXPEDITION COMMENDATION" };
        AstralUiKit.StyleMonoLabel(_header, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        debriefCol.AddChild(_header);

        _summary = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        debriefCol.AddChild(_summary);

        _events = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        debriefCol.AddChild(_events);
    }

    /// <summary>
    /// Shows <paramref name="debrief"/> in <paramref name="accent"/>. A block with no line under its account hides
    /// the line but leaves the text it last showed there.
    /// </summary>
    public void Show(RunEndDebriefModel debrief, Color accent)
    {
        ArgumentNullException.ThrowIfNull(debrief);
        _accentStrip.Color = accent;
        _header.AddThemeColorOverride("font_color", accent);
        _debriefPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(
                debrief.Victory ? AstralPalette.HairlineStrong : RunEndPalette.DefeatDebriefBorder,
                cornerRadius: 2));

        _header.Text = debrief.Header;
        _summary.SetGlossaryText(debrief.Summary, fontSize: 13, baseColor: AstralPalette.TextPrimary);
        _events.Visible = debrief.Events is not null;
        if (debrief.Events is not null)
        {
            _events.SetGlossaryText(debrief.Events, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        }
    }

    private static VBoxContainer AddColumn(HBoxContainer debriefShell)
    {
        var debriefMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        debriefMargin.AddThemeConstantOverride("margin_left", 16);
        debriefMargin.AddThemeConstantOverride("margin_right", 16);
        debriefMargin.AddThemeConstantOverride("margin_top", 12);
        debriefMargin.AddThemeConstantOverride("margin_bottom", 12);
        debriefShell.AddChild(debriefMargin);

        var debriefCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        debriefCol.AddThemeConstantOverride("separation", 6);
        debriefMargin.AddChild(debriefCol);
        return debriefCol;
    }
}
