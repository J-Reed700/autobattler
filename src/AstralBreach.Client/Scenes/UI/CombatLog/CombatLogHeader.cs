using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// The log's clean architectural header row: its title, how many lines it holds, and the ALL and CMD buttons that
/// filter it.
/// </summary>
internal sealed class CombatLogHeader
{
    private readonly Label _countLabel;
    private readonly Button _allFilterButton;
    private readonly Button _cmdFilterButton;

    /// <summary>Builds the row at the end of <paramref name="parent"/>, counting no lines yet.</summary>
    public CombatLogHeader(Container parent)
    {
        var headerRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        headerRow.AddThemeConstantOverride("separation", 6);
        parent.AddChild(headerRow);

        var title = new Label
        {
            Text = "COMBAT LOG",
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(title, AstralPalette.TextDim, fontSize: 10);
        headerRow.AddChild(title);

        _countLabel = new Label
        {
            Text = "0",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_countLabel, 10, AstralPalette.TextDim, bold: true);
        headerRow.AddChild(_countLabel);

        _allFilterButton = CreateFilterButton("ALL", "Show all combat telemetry events");
        _allFilterButton.Pressed += () => FilterChosen?.Invoke(false);
        headerRow.AddChild(_allFilterButton);

        _cmdFilterButton = CreateFilterButton("CMD", "Show only Commander damage, fatal hits, waves, and pulse dividers");
        _cmdFilterButton.Pressed += () => FilterChosen?.Invoke(true);
        headerRow.AddChild(_cmdFilterButton);
    }

    /// <summary>Raised when a filter button is pressed: true for CMD, which keeps only the commander's lines.</summary>
    public event Action<bool>? FilterChosen;

    /// <summary>Shows <paramref name="count"/> as the number of lines the log holds.</summary>
    public void ShowCount(string count) => _countLabel.Text = count;

    /// <summary>Marks the filter button that is on: CMD when <paramref name="commanderOnly"/>, ALL otherwise.</summary>
    public void ShowFilter(bool commanderOnly)
    {
        AstralUiKit.ApplySegmentedState(_allFilterButton, !commanderOnly, AstralPalette.AccentBrass);
        ApplyCompactFilterPadding(_allFilterButton);
        AstralUiKit.ApplySegmentedState(_cmdFilterButton, commanderOnly, AstralPalette.EnemyAccent);
        ApplyCompactFilterPadding(_cmdFilterButton);
    }

    private static Button CreateFilterButton(string text, string tooltip)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            CustomMinimumSize = new Vector2(36.0f, 22.0f),
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 10);
        if (ClientFonts.MonoBoldFont is not null)
        {
            btn.AddThemeFontOverride("font", new FontVariation { BaseFont = ClientFonts.MonoBoldFont, SpacingGlyph = 1 });
        }
        return btn;
    }

    private static void ApplyCompactFilterPadding(Button btn)
    {
        foreach (string state in new[] { "normal", "hover", "pressed" })
        {
            if (btn.GetThemeStylebox(state) is StyleBoxFlat sb)
            {
                sb.ContentMarginLeft = 7.0f;
                sb.ContentMarginRight = 7.0f;
                sb.ContentMarginTop = 2.0f;
                sb.ContentMarginBottom = 2.0f;
            }
        }
    }
}
