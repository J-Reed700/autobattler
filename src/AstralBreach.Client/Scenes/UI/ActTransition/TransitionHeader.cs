using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The act transition's centered cinematic chapter header: the act completed, the next act's title and subtitle.</summary>
internal sealed class TransitionHeader
{
    private readonly Label _eyebrow;
    private readonly Label _title;
    private readonly Label _subtitle;

    /// <summary>Builds the header into <paramref name="rootCol"/>, with placeholder text.</summary>
    public TransitionHeader(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Centered Cinematic Chapter Header
        var headerCol = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        headerCol.AddThemeConstantOverride("separation", 8);
        rootCol.AddChild(headerCol);

        _eyebrow = new Label
        {
            Text = "ACT I COMPLETE  ·  SECTOR BREACHED",
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_eyebrow, 11, AstralPalette.AccentBrass, bold: true, letterSpacing: 3);
        headerCol.AddChild(_eyebrow);

        _title = new Label
        {
            Text = "SECTOR BREACHED",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_title, 34, AstralPalette.TextPrimary, bold: true, letterSpacing: 2);
        headerCol.AddChild(_title);

        headerCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));

        _subtitle = new Label
        {
            Text = "Approaching next sector.",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(_subtitle, 15, AstralPalette.TextSecondary);
        headerCol.AddChild(_subtitle);
    }

    /// <summary>Shows <paramref name="header"/>.</summary>
    public void Show(TransitionHeaderModel header)
    {
        ArgumentNullException.ThrowIfNull(header);
        _eyebrow.Text = header.Eyebrow;
        _title.Text = header.Title;
        _subtitle.Text = header.Subtitle;
    }
}
