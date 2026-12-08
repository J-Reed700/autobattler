using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// The log's header: title and count on the top row, category filter pills (<c>ALL</c>, <c>CAST</c>, <c>HEAL</c>,
/// <c>DMG</c>, <c>CMD</c>) beneath, and a live search box to isolate any unit or ability.
/// </summary>
internal sealed class CombatLogHeader
{
    private readonly Label _countLabel;
    private readonly LineEdit _searchInput;
    private readonly Dictionary<CombatLogFilter, (Button Button, Color Accent)> _filterButtons = [];

    /// <summary>Builds the header controls at the end of <paramref name="parent"/>, counting no lines yet.</summary>
    public CombatLogHeader(Container parent)
    {
        _countLabel = AddTitleRow(parent);
        AddFilterRow(parent);
        _searchInput = AddSearchRow(parent);
    }

    /// <summary>Raised when a category filter button is pressed.</summary>
    public event Action<CombatLogFilter>? FilterChosen;

    /// <summary>Raised whenever the search input text changes.</summary>
    public event Action<string>? SearchChanged;

    /// <summary>Shows <paramref name="count"/> as the number of visible/total lines the log holds.</summary>
    public void ShowCount(string count) => _countLabel.Text = count;

    /// <summary>Highlights <paramref name="activeFilter"/> among the category pills.</summary>
    public void ShowFilter(CombatLogFilter activeFilter)
    {
        foreach ((CombatLogFilter filter, (Button button, Color accent)) in _filterButtons)
        {
            AstralUiKit.ApplySegmentedState(button, filter == activeFilter, accent);
            ApplyCompactFilterPadding(button);
        }
    }

    /// <summary>Clears any active search text without emitting an extra event when already empty.</summary>
    public void ClearSearch()
    {
        if (_searchInput.Text.Length > 0)
        {
            _searchInput.Text = string.Empty;
        }
    }

    private static Label AddTitleRow(Container parent)
    {
        var headerRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        headerRow.AddThemeConstantOverride("separation", 6);
        parent.AddChild(headerRow);

        var title = new Label
        {
            Text = CombatLogText.Title,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            VerticalAlignment = VerticalAlignment.Center
        };
        AstralUiKit.StyleEyebrowLabel(title, AstralPalette.TextDim, fontSize: 10);
        headerRow.AddChild(title);

        var countLabel = new Label
        {
            Text = "0",
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(countLabel, 10, AstralPalette.TextDim, bold: true);
        headerRow.AddChild(countLabel);
        return countLabel;
    }

    private void AddFilterRow(Container parent)
    {
        var filterRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        filterRow.AddThemeConstantOverride("separation", 4);
        parent.AddChild(filterRow);

        AddFilterButton(filterRow, CombatLogFilter.All, CombatLogText.AllLabel, CombatLogText.AllTooltip, AstralPalette.AccentBrass);
        AddFilterButton(filterRow, CombatLogFilter.Cast, CombatLogText.CastLabel, CombatLogText.CastTooltip, AstralPalette.ManaBlue);
        AddFilterButton(filterRow, CombatLogFilter.Heal, CombatLogText.HealLabel, CombatLogText.HealTooltip, AstralPalette.HpGreen);
        AddFilterButton(filterRow, CombatLogFilter.Damage, CombatLogText.DamageLabel, CombatLogText.DamageTooltip, AstralPalette.EnemyAccent);
        AddFilterButton(filterRow, CombatLogFilter.Commander, CombatLogText.CommanderLabel, CombatLogText.CommanderTooltip, AstralPalette.AccentBrassBright);
    }

    private void AddFilterButton(HBoxContainer row, CombatLogFilter filter, string text, string tooltip, Color accent)
    {
        var btn = new Button
        {
            Text = text,
            TooltipText = tooltip,
            CustomMinimumSize = new Vector2(0.0f, 22.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            FocusMode = Control.FocusModeEnum.None,
            MouseDefaultCursorShape = Control.CursorShape.PointingHand
        };
        btn.AddThemeFontSizeOverride("font_size", 10);
        btn.AddThemeFontOverride("font", new FontVariation { BaseFont = ClientFonts.MonoBoldFont, SpacingGlyph = 1 });
        btn.Pressed += () => FilterChosen?.Invoke(filter);
        row.AddChild(btn);
        _filterButtons[filter] = (btn, accent);
    }

    private LineEdit AddSearchRow(Container parent)
    {
        var search = new LineEdit
        {
            PlaceholderText = CombatLogText.SearchPlaceholder,
            ClearButtonEnabled = true,
            CustomMinimumSize = new Vector2(0.0f, 24.0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        search.AddThemeFontOverride("font", ClientFonts.MonoFont);
        search.AddThemeFontSizeOverride("font_size", 11);
        search.AddThemeColorOverride("font_color", AstralPalette.TextPrimary);
        search.AddThemeColorOverride("font_placeholder_color", AstralPalette.TextDim);

        StyleBoxFlat normal = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        normal.ContentMarginLeft = 8.0f;
        normal.ContentMarginRight = 6.0f;
        normal.ContentMarginTop = 2.0f;
        normal.ContentMarginBottom = 2.0f;
        StyleBoxFlat focus = AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass, cornerRadius: 2);
        focus.ContentMarginLeft = 8.0f;
        focus.ContentMarginRight = 6.0f;
        focus.ContentMarginTop = 2.0f;
        focus.ContentMarginBottom = 2.0f;
        search.AddThemeStyleboxOverride("normal", normal);
        search.AddThemeStyleboxOverride("focus", focus);

        search.TextChanged += text => SearchChanged?.Invoke(text);
        parent.AddChild(search);
        return search;
    }

    private static void ApplyCompactFilterPadding(Button btn)
    {
        foreach (string state in new[] { "normal", "hover", "pressed" })
        {
            if (btn.GetThemeStylebox(state) is StyleBoxFlat sb)
            {
                sb.ContentMarginLeft = 5.0f;
                sb.ContentMarginRight = 5.0f;
                sb.ContentMarginTop = 2.0f;
                sb.ContentMarginBottom = 2.0f;
            }
        }
    }
}
