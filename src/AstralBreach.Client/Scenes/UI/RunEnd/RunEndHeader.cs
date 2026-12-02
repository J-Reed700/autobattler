using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The outcome header: the run's eyebrow, the outcome's title and subtitle, and a filigree divider in its accent.</summary>
internal sealed class RunEndHeader
{
    private readonly Label _eyebrow;
    private readonly Label _title;
    private readonly Label _subtitle;
    private readonly VBoxContainer _dividerHost;

    /// <summary>Builds the header into <paramref name="rootCol"/>, with placeholder text until shown.</summary>
    public RunEndHeader(VBoxContainer rootCol)
    {
        ArgumentNullException.ThrowIfNull(rootCol);

        // Outcome Header
        var titleBox = new VBoxContainer();
        titleBox.AddThemeConstantOverride("separation", 6);
        rootCol.AddChild(titleBox);

        _eyebrow = new Label
        {
            Text = "EXPEDITION ARCHIVE",
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AstralUiKit.StyleMonoLabel(_eyebrow, 11, AstralPalette.TextSecondary, bold: true, letterSpacing: 2);
        titleBox.AddChild(_eyebrow);

        _title = new Label
        {
            Text = "BREACH CONQUERED",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(_title, 36, AstralPalette.AccentBrass, bold: true, letterSpacing: 2);
        titleBox.AddChild(_title);

        _subtitle = new Label
        {
            Text = string.Empty,
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(_subtitle, 14, AstralPalette.TextSecondary);
        titleBox.AddChild(_subtitle);

        _dividerHost = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _dividerHost.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.55f));
        rootCol.AddChild(_dividerHost);
    }

    /// <summary>Shows <paramref name="outcome"/>, its title and divider in <paramref name="accent"/>.</summary>
    public void Show(RunEndOutcomeModel outcome, Color accent)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        _eyebrow.Text = outcome.Eyebrow;
        _title.Text = outcome.Title;
        _title.AddThemeColorOverride("font_color", accent);
        _subtitle.Text = outcome.Subtitle;
        NodeChildren.Clear(_dividerHost);
        _dividerHost.AddChild(AstralUiKit.CreateFiligreeDivider(accent, 0.55f));
    }
}
