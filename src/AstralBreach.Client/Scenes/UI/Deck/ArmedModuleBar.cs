using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The bar that names the module armed for mounting, with CANCEL EQUIP; hidden while none is armed.</summary>
internal sealed class ArmedModuleBar
{
    private readonly PanelContainer _bar;
    private readonly HBoxContainer _content;
    private readonly Action _disarm;

    /// <summary>Builds the bar, hidden, at the foot of <paramref name="column"/>; CANCEL EQUIP calls <paramref name="disarm"/>.</summary>
    public ArmedModuleBar(VBoxContainer column, Action disarm)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(disarm);
        _disarm = disarm;
        _bar = new PanelContainer
        {
            Visible = false,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _bar.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass, cornerRadius: 2));
        column.AddChild(_bar);

        var armedBarShell = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        armedBarShell.AddThemeConstantOverride("separation", 0);
        _bar.AddChild(armedBarShell);
        armedBarShell.AddChild(AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f, vertical: true));

        var armedMargin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        armedMargin.AddThemeConstantOverride("margin_left", 12);
        armedMargin.AddThemeConstantOverride("margin_right", 12);
        armedMargin.AddThemeConstantOverride("margin_top", 8);
        armedMargin.AddThemeConstantOverride("margin_bottom", 8);
        armedBarShell.AddChild(armedMargin);

        _content = new HBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _content.AddThemeConstantOverride("separation", 12);
        armedMargin.AddChild(_content);
    }

    /// <summary>Shows the armed module's <paramref name="readout"/>, or hides the bar when it is null.</summary>
    public void Show(string? readout)
    {
        NodeChildren.Clear(_content);
        if (readout is null)
        {
            _bar.Visible = false;
            return;
        }

        _bar.Visible = true;
        var tagLbl = new Label
        {
            Text = "EQUIP MODE ARMED",
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        AstralUiKit.StyleMonoLabel(tagLbl, 10, AstralPalette.AccentBrass, bold: true, letterSpacing: 1);
        _content.AddChild(tagLbl);

        _content.AddChild(AstralUiKit.CreateVerticalRule(18f));

        var readoutText = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        readoutText.SetGlossaryText(readout, 12, AstralPalette.TextPrimary);
        _content.AddChild(readoutText);

        Button cancelBtn = AstralUiKit.CreateGhostButton("CANCEL EQUIP", 28, 10);
        cancelBtn.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        cancelBtn.Pressed += _disarm;
        _content.AddChild(cancelBtn);
    }
}
