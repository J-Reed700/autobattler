using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// The run end's built scene: the backdrop, and a centered summary panel holding the outcome header, the commander, the
/// telemetry grid, the debrief block, the final boss trophy, the relics recovered and the way out. It shows what the
/// run end's state holds, and forwards the player's dressing and departure as its signals.
/// </summary>
internal sealed class LiveRunEnd
{
    // The summary's top and bottom padding, small enough that the tightest debrief, with its shelf of
    // RelicCard.Height cards, fits on one screen without scrolling.
    private const int SummaryPaddingVertical = 16;

    private readonly RunEndState _state;
    private readonly SwitchableBackdrop _backdrop;
    private readonly ColorRect _topAccentBar;
    private readonly RunEndHeader _header;
    private readonly RunEndCommanderTray _commander;
    private readonly RunEndScorePanel _score;
    private readonly RunEndStatGrid _stats;
    private readonly RunEndDebrief _debrief;
    private readonly CosmeticTrophyShowcase _victoryTrophy;
    private readonly CosmeticTrophyShowcase _masteryTrophies;
    private readonly RunEndRelicShelf _relics;

    /// <summary>Builds the run end's scene into <paramref name="screen"/>.</summary>
    public LiveRunEnd(ArtLibrary art, Control screen, RunEndState state, RunEndSignals signals)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.MouseFilter = Control.MouseFilterEnum.Stop;
        _backdrop = new SwitchableBackdrop(art, scrimAlpha: 0.46f);
        screen.AddChild(_backdrop.Host);

        VBoxContainer panelShell = AddSummaryPanel(AddCenteredScroll(screen));
        _topAccentBar = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, 2.0f);
        panelShell.AddChild(_topAccentBar);
        VBoxContainer rootCol = AddRootColumn(panelShell);

        _header = new RunEndHeader(rootCol);
        _commander = new RunEndCommanderTray(art, rootCol);
        _score = new RunEndScorePanel(rootCol);
        _stats = new RunEndStatGrid(rootCol);
        _debrief = new RunEndDebrief(rootCol);

        _victoryTrophy = new CosmeticTrophyShowcase(art, "FINAL BOSS COSMETIC TROPHY (0 STATS · ADDED ON TOP)");
        _victoryTrophy.EquipCosmeticRequested += (commander, slot, cosmetic) => signals.Equip(commander, slot, cosmetic);
        rootCol.AddChild(_victoryTrophy);

        _masteryTrophies = new CosmeticTrophyShowcase(art, "PRESTIGE MASTERY UNLOCKED (0 STATS · ADDED ON TOP)");
        _masteryTrophies.EquipCosmeticRequested += (commander, slot, cosmetic) => signals.Equip(commander, slot, cosmetic);
        rootCol.AddChild(_masteryTrophies);

        _relics = new RunEndRelicShelf(art, rootCol);
        rootCol.AddChild(AstralUiKit.CreateFiligreeDivider(AstralPalette.HairlineStrong, 0.65f));
        RunEndActions.Add(rootCol, signals.PlayAgain, signals.OpenLeaderboard, signals.ReturnToTitle);
    }

    /// <summary>Shows the backdrop the state's summary names.</summary>
    /// <exception cref="InvalidOperationException">The state hasn't been given a summary yet.</exception>
    public void ShowBackdrop() => _backdrop.Show(_state.Shown.BackdropKey);

    /// <summary>Shows the summary the state holds.</summary>
    public void Show()
    {
        RunEndModel summary = _state.Shown;
        Color accent = RunEndPalette.Of(summary.Outcome.Accent);
        CommanderCosmeticLook look = CommanderCosmeticLook.From(_state.Cosmetics, summary.Commander.Id, _state.Catalog);
        _topAccentBar.Color = accent;
        _header.Show(summary.Outcome, accent);
        _commander.Show(summary.Commander, look);
        _score.Show(summary.Telemetry.Score);
        _stats.Show(summary.Telemetry.Stats);
        _debrief.Show(summary.Debrief, accent);
        _victoryTrophy.ShowTrophy(summary.Trophy, summary.Commander.Id, _state.Catalog, _state.Cosmetics);
        _masteryTrophies.ShowTrophies(_state.MasteryUnlocks, summary.Commander.Id, _state.Catalog, _state.Cosmetics);
        _relics.Show(summary.Relics);
    }

    /// <summary>Redraws the commander tray and victory/mastery trophies as the commander now wears <paramref name="cosmetics"/>.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _victoryTrophy.RefreshHeroCosmetics(cosmetics);
        _masteryTrophies.RefreshHeroCosmetics(cosmetics);
        if (_state.Summarised)
        {
            _commander.RefreshCosmetics(CommanderCosmeticLook.From(cosmetics, _state.Shown.Commander.Id, _state.Catalog));
        }
    }

    // The scroll the summary sits in, padded, and the container that centers it.
    private static CenterContainer AddCenteredScroll(Control screen)
    {
        var scroll = new ScrollContainer
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            VerticalScrollMode = ScrollContainer.ScrollMode.Auto
        };
        scroll.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.AddChild(scroll);

        var outerMargin = new MarginContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerMargin.AddThemeConstantOverride("margin_left", 56);
        outerMargin.AddThemeConstantOverride("margin_right", 56);
        outerMargin.AddThemeConstantOverride("margin_top", 14);
        outerMargin.AddThemeConstantOverride("margin_bottom", 14);
        scroll.AddChild(outerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerMargin.AddChild(center);
        return center;
    }

    // The summary panel, and the column inside it that its accent bar and content stack in.
    private static VBoxContainer AddSummaryPanel(CenterContainer center)
    {
        var summaryPanel = new PanelContainer
        {
            CustomMinimumSize = new Vector2(880f, 0f)
        };
        summaryPanel.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                RunEndPalette.PanelFill,
                AstralPalette.HairlineStrong,
                cornerRadius: 3,
                borderWidth: 1,
                shadowSize: 22));
        center.AddChild(summaryPanel);

        var panelShell = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panelShell.AddThemeConstantOverride("separation", 0);
        summaryPanel.AddChild(panelShell);
        return panelShell;
    }

    // The padded column the summary's sections stack in.
    private static VBoxContainer AddRootColumn(VBoxContainer panelShell)
    {
        var innerMargin = new MarginContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        innerMargin.AddThemeConstantOverride("margin_left", 36);
        innerMargin.AddThemeConstantOverride("margin_right", 36);
        innerMargin.AddThemeConstantOverride("margin_top", SummaryPaddingVertical);
        innerMargin.AddThemeConstantOverride("margin_bottom", SummaryPaddingVertical);
        panelShell.AddChild(innerMargin);

        var rootCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        rootCol.AddThemeConstantOverride("separation", 12);
        innerMargin.AddChild(rootCol);
        return rootCol;
    }
}
