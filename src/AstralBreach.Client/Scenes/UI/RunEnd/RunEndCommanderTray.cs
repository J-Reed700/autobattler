using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// The commander identity tray: the commander's portrait, or their initial when it has no art, their name and title,
/// and a line of run telemetry.
/// </summary>
internal sealed class RunEndCommanderTray
{
    private readonly ArtLibrary _art;
    private readonly TextureRect _portrait;
    private readonly Label _initial;
    private readonly Label _name;
    private readonly Label _meta;

    /// <summary>Builds the tray into <paramref name="rootCol"/>, with placeholder text until shown.</summary>
    public RunEndCommanderTray(ArtLibrary art, VBoxContainer rootCol)
    {
        _art = art;
        ArgumentNullException.ThrowIfNull(rootCol);
        HBoxContainer cmdRow = AddRow(rootCol);
        MarginContainer portraitPad = AddPortraitFrame(cmdRow);

        _portrait = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Visible = false
        };
        portraitPad.AddChild(_portrait);

        _initial = new Label
        {
            Text = "V",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleDisplayLabel(_initial, 26, AstralPalette.AccentBrass, bold: true);
        portraitPad.AddChild(_initial);

        VBoxContainer cmdInfoCol = AddInfoColumn(cmdRow);
        _name = new Label { Text = "Commander", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(_name, 18, AstralPalette.TextPrimary, bold: true);
        cmdInfoCol.AddChild(_name);

        _meta = new Label { Text = string.Empty, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleMonoLabel(_meta, 11, AstralPalette.TextMuted, letterSpacing: 1);
        cmdInfoCol.AddChild(_meta);
    }

    /// <summary>Shows <paramref name="commander"/>.</summary>
    public void Show(RunEndCommanderModel commander)
    {
        ArgumentNullException.ThrowIfNull(commander);
        Texture2D? portrait = _art.GetUnitPortrait(commander.PortraitUnit);

        _portrait.Texture = portrait;
        _portrait.Visible = portrait is not null;
        _initial.Visible = portrait is null;
        _initial.Text = commander.Initial;
        _name.Text = commander.Name;
        _meta.Text = commander.Meta;
    }

    private static HBoxContainer AddRow(VBoxContainer rootCol)
    {
        // Commander Identity Tray
        var commanderTray = new PanelContainer();
        commanderTray.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2));
        rootCol.AddChild(commanderTray);

        var cmdMargin = new MarginContainer();
        cmdMargin.AddThemeConstantOverride("margin_left", 16);
        cmdMargin.AddThemeConstantOverride("margin_right", 16);
        cmdMargin.AddThemeConstantOverride("margin_top", 12);
        cmdMargin.AddThemeConstantOverride("margin_bottom", 12);
        commanderTray.AddChild(cmdMargin);

        var cmdRow = new HBoxContainer();
        cmdRow.AddThemeConstantOverride("separation", 16);
        cmdMargin.AddChild(cmdRow);
        return cmdRow;
    }

    private static MarginContainer AddPortraitFrame(HBoxContainer cmdRow)
    {
        var portraitFrame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(72f, 72f),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        portraitFrame.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.HairlineStrong, cornerRadius: 2));
        cmdRow.AddChild(portraitFrame);

        var portraitPad = new MarginContainer();
        portraitPad.AddThemeConstantOverride("margin_left", 4);
        portraitPad.AddThemeConstantOverride("margin_right", 4);
        portraitPad.AddThemeConstantOverride("margin_top", 4);
        portraitPad.AddThemeConstantOverride("margin_bottom", 4);
        portraitFrame.AddChild(portraitPad);
        return portraitPad;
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
