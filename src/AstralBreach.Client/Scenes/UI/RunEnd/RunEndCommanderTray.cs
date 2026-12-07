using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// The commander identity tray: the commander's 60x60 cosmetic-framed portrait, their name and title,
/// run telemetry, and a compact strip of worn cosmetics and active set resonance.
/// </summary>
internal sealed class RunEndCommanderTray
{
    private readonly ArtLibrary _art;
    private readonly CosmeticPortraitFrame _portrait;
    private readonly Label _name;
    private readonly Label _meta;
    private readonly VBoxContainer _trophiesHost;

    /// <summary>Builds the tray into <paramref name="rootCol"/>, with placeholder text until shown.</summary>
    public RunEndCommanderTray(ArtLibrary art, VBoxContainer rootCol)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(rootCol);
        HBoxContainer cmdRow = AddRow(rootCol);

        _portrait = new CosmeticPortraitFrame(60.0f, AstralPalette.HairlineStrong, margin: 3.0f);
        cmdRow.AddChild(_portrait);

        VBoxContainer cmdInfoCol = AddInfoColumn(cmdRow);
        _name = new Label { Text = "Commander", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(_name, 18, AstralPalette.TextPrimary, bold: true);
        cmdInfoCol.AddChild(_name);

        _meta = new Label { Text = string.Empty, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(_meta, 11, AstralPalette.TextMuted, letterSpacing: 1);
        cmdInfoCol.AddChild(_meta);

        _trophiesHost = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, Visible = false };
        cmdInfoCol.AddChild(_trophiesHost);
    }

    /// <summary>Shows <paramref name="commander"/> wearing <paramref name="cosmetics"/>.</summary>
    public void Show(RunEndCommanderModel commander, CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(cosmetics);
        _portrait.SetPortrait(_art.GetUnitPortrait(commander.PortraitUnit));
        _name.Text = commander.Name;
        _meta.Text = commander.Meta;
        RefreshCosmetics(cosmetics);
    }

    /// <summary>Refreshes the portrait framing and worn trophies chip strip.</summary>
    public void RefreshCosmetics(CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _portrait.ApplyCosmetics(cosmetics);
        NodeChildren.Clear(_trophiesHost);
        CosmeticTrophyChips.AddStrip(_trophiesHost, cosmetics);
        _trophiesHost.Visible = _trophiesHost.GetChildCount() > 0;
    }

    private static HBoxContainer AddRow(VBoxContainer rootCol)
    {
        var commanderTray = new PanelContainer();
        commanderTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        rootCol.AddChild(commanderTray);

        var cmdMargin = new MarginContainer();
        cmdMargin.AddThemeConstantOverride("margin_left", 16);
        cmdMargin.AddThemeConstantOverride("margin_right", 16);
        cmdMargin.AddThemeConstantOverride("margin_top", 8);
        cmdMargin.AddThemeConstantOverride("margin_bottom", 8);
        commanderTray.AddChild(cmdMargin);

        var cmdRow = new HBoxContainer();
        cmdRow.AddThemeConstantOverride("separation", 16);
        cmdMargin.AddChild(cmdRow);
        return cmdRow;
    }

    private static VBoxContainer AddInfoColumn(HBoxContainer cmdRow)
    {
        var cmdInfoCol = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center
        };
        cmdInfoCol.AddThemeConstantOverride("separation", 4);
        cmdRow.AddChild(cmdInfoCol);
        return cmdInfoCol;
    }
}
