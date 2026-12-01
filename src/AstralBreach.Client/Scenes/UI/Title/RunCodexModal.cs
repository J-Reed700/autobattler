using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>The run codex: the player's lifetime figures over a scrolling list of their latest expeditions.</summary>
internal sealed class RunCodexModal
{
    private readonly TitleModal _modal;
    private readonly CodexKpiStrip _kpis;
    private readonly Label _historyHeading;
    private readonly VBoxContainer _runs;

    /// <summary>Builds the codex, closed and empty, over <paramref name="title"/>.</summary>
    public RunCodexModal(Control title)
    {
        _modal = new TitleModal(
            title,
            new TitleModalLook("RunCodexOverlay", 50, 540.0f, AstralPalette.HairlineStrong, AstralPalette.AccentBrass, 14),
            "EXPEDITION ARCHIVE",
            "RUN CODEX");
        VBoxContainer column = _modal.Column;
        column.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.AccentBrass, 0.45f));
        _kpis = new CodexKpiStrip(column);

        _historyHeading = new Label();
        AstralUiKit.StyleEyebrowLabel(_historyHeading, AstralPalette.TextDim, fontSize: 10);
        column.AddChild(_historyHeading);

        var runsScroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        column.AddChild(runsScroll);

        _runs = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        _runs.AddThemeConstantOverride("separation", 6);
        runsScroll.AddChild(_runs);
    }

    /// <summary>Whether the codex is open over the title.</summary>
    public bool IsOpen => _modal.IsOpen;

    /// <summary>Opens the codex over the title.</summary>
    public void Open() => _modal.Open();

    /// <summary>Closes the codex.</summary>
    public void Close() => _modal.Close();

    /// <summary>Redraws the codex's figures and expeditions from <paramref name="codex"/>.</summary>
    public void Show(RunCodexModel codex)
    {
        ArgumentNullException.ThrowIfNull(codex);
        _kpis.Show(codex.Kpis);
        ShowHistoryHeading(codex.HistoryHeading);
        NodeChildren.Clear(_runs);
        if (codex.Runs.Count == 0)
        {
            AddEmptyArchive(_runs);
            return;
        }

        foreach (CodexRunRowModel run in codex.Runs)
        {
            _runs.AddChild(CodexRunRow.Create(run));
        }
    }

    // The heading gets its first text while the codex is hidden, and a hidden label keeps the size it had until the
    // codex next lays it out: an empty label's, here. So when the text changes, the heading takes its new text's size
    // at once, as a label built with its text does.
    private void ShowHistoryHeading(string heading)
    {
        if (_historyHeading.Text == heading)
        {
            return;
        }

        _historyHeading.Text = heading;
        _historyHeading.ResetSize();
    }

    private static void AddEmptyArchive(VBoxContainer runs)
    {
        var emptyPanel = new PanelContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
        };
        emptyPanel.AddThemeStyleboxOverride("panel", AstralUiKit.MakeInsetTrayStyle());
        runs.AddChild(emptyPanel);

        var emptyMargin = new MarginContainer();
        emptyMargin.AddThemeConstantOverride("margin_left", 16);
        emptyMargin.AddThemeConstantOverride("margin_right", 16);
        emptyMargin.AddThemeConstantOverride("margin_top", 28);
        emptyMargin.AddThemeConstantOverride("margin_bottom", 28);
        emptyPanel.AddChild(emptyMargin);

        var emptyLbl = new Label
        {
            Text = "No completed expeditions recorded yet. Embark into the Breach to populate your Run Codex.",
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(emptyLbl, fontSize: 14, color: AstralPalette.TextMuted);
        emptyMargin.AddChild(emptyLbl);
    }
}
