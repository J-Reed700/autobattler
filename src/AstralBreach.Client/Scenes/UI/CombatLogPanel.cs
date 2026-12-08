using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Domain.Events;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Sleek matte telemetry combat log displaying IBM Plex Mono entries with muted timestamps,
/// crisp off-white actor names, category filters, live unit/ability search, and semantic accents.
/// </summary>
public sealed partial class CombatLogPanel : PanelContainer
{
    private readonly CombatLogBook _book = new();

    private CombatLogHeader? _header;
    private RichTextLabel? _logText;
    private CombatLogFilter _activeFilter = CombatLogFilter.All;
    private string _searchQuery = string.Empty;
    private bool _uiBuilt;

    public string? KillingBlowSummary => _book.KillingBlowSummary;
    public IReadOnlyList<string> RecentCommanderEvents => _book.RecentCommanderEvents;

    private CombatLogHeader Header => _header ?? throw new InvalidOperationException("The combat log has not been built yet.");

    private RichTextLabel LogText => _logText ?? throw new InvalidOperationException("The combat log has not been built yet.");

    public override void _Ready()
    {
        BuildUiIfNeeded();
    }

    public void ResetForBattle(IContentCatalog catalog, BattleSnapshot initialSnapshot)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(initialSnapshot);

        BuildUiIfNeeded();
        _searchQuery = string.Empty;
        Header.ClearSearch();
        _book.Reset(catalog, initialSnapshot);
        RefreshDisplay();
    }

    public void RecordEvents(BattleSnapshot currentSnapshot, IReadOnlyList<IDomainEvent> events)
    {
        ArgumentNullException.ThrowIfNull(currentSnapshot);
        ArgumentNullException.ThrowIfNull(events);

        BuildUiIfNeeded();
        int linesBefore = _book.LinesLogged;
        _book.Record(currentSnapshot, events);
        if (_book.LinesLogged != linesBefore)
        {
            RefreshDisplay();
        }
    }

    private void RefreshDisplay()
    {
        CombatLogDisplay display = _book.Display(_activeFilter, _searchQuery);
        LogText.Text = display.Text;
        Header.ShowCount(display.Count);
        Header.ShowFilter(_activeFilter);
    }

    private void BuildUiIfNeeded()
    {
        if (_uiBuilt)
        {
            return;
        }

        _uiBuilt = true;
        CustomMinimumSize = new Vector2(296, 200);
        AddThemeStyleboxOverride("panel", CreateBackdropStyle());

        var outerMargin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        outerMargin.AddThemeConstantOverride("margin_left", 10);
        outerMargin.AddThemeConstantOverride("margin_right", 10);
        outerMargin.AddThemeConstantOverride("margin_top", 8);
        outerMargin.AddThemeConstantOverride("margin_bottom", 8);
        AddChild(outerMargin);

        var vbox = new VBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        vbox.AddThemeConstantOverride("separation", 6);
        outerMargin.AddChild(vbox);

        _header = new CombatLogHeader(vbox);
        _header.FilterChosen += SetFilter;
        _header.SearchChanged += SetSearchQuery;

        vbox.AddChild(new ColorRect
        {
            Color = AstralPalette.Hairline,
            CustomMinimumSize = new Vector2(0.0f, 1.0f),
            MouseFilter = MouseFilterEnum.Ignore
        });

        _logText = CreateLogText();
        vbox.AddChild(_logText);

        Header.ShowFilter(_activeFilter);
    }

    private static StyleBoxFlat CreateBackdropStyle() => AstralUiKit.MakeTacticalPanel(
        CombatLogPalette.Backdrop,
        AstralPalette.Hairline,
        cornerRadius: 3,
        borderWidth: 1,
        shadowSize: 8);

    private static RichTextLabel CreateLogText()
    {
        var logText = new RichTextLabel
        {
            BbcodeEnabled = true,
            ScrollFollowing = true,
            SelectionEnabled = true,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill
        };
        logText.AddThemeFontOverride("normal_font", ClientFonts.MonoFont);
        logText.AddThemeFontOverride("italics_font", ClientFonts.MonoFont);
        logText.AddThemeFontOverride("bold_font", ClientFonts.MonoBoldFont);
        logText.AddThemeFontOverride("bold_italics_font", ClientFonts.MonoBoldFont);
        logText.AddThemeFontSizeOverride("normal_font_size", 11);
        logText.AddThemeFontSizeOverride("bold_font_size", 11);
        logText.AddThemeConstantOverride("line_separation", 3);
        logText.AddThemeColorOverride("default_color", AstralPalette.TextSecondary);
        return logText;
    }

    private void SetFilter(CombatLogFilter filter)
    {
        if (_activeFilter == filter)
        {
            return;
        }

        _activeFilter = filter;
        RefreshDisplay();
    }

    private void SetSearchQuery(string query)
    {
        if (string.Equals(_searchQuery, query, StringComparison.Ordinal))
        {
            return;
        }

        _searchQuery = query;
        RefreshDisplay();
    }
}
