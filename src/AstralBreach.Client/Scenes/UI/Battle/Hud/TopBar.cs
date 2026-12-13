using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top tactical telemetry bar: a faction accent hairline over a continuous matte obsidian bar holding, left to
/// right, the commander's portrait, the encounter, the telemetry cells, the resource pills, the relic strip and the
/// utility buttons. The commander's faction tints the hairline, the bar and the portrait's frame.
/// </summary>
internal sealed class TopBar
{
    private readonly ColorRect _accentStrip;
    private readonly StyleBoxFlat _barStyle;

    /// <summary>Builds the bar at the end of <paramref name="root"/>.</summary>
    public TopBar(ArtLibrary art, VBoxContainer root, BattleScreenState state)
    {
        _accentStrip = AstralUiKit.CreateAccentStrip(AstralPalette.AccentBrass, thickness: BattleLayout.AccentStripHeight);
        root.AddChild(_accentStrip);

        var bar = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0, BattleLayout.TopBarHeight)
        };
        _barStyle = new StyleBoxFlat
        {
            BgColor = BattleScreenPalette.TopBar,
            BorderColor = AstralPalette.Hairline,
            BorderWidthBottom = 1,
            ContentMarginLeft = 10.0f,
            ContentMarginRight = 10.0f,
            ContentMarginTop = 6.0f,
            ContentMarginBottom = 6.0f
        };
        bar.AddThemeStyleboxOverride("panel", _barStyle);
        root.AddChild(bar);

        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        row.AddThemeConstantOverride("separation", 7);
        bar.AddChild(row);

        Portrait = new CommanderPortrait(art, row);
        Encounter = new EncounterReadout(row);
        Telemetry = new TelemetryCells(row);
        Pills = new ResourcePills(row, state);
        Relics = new RelicChipStrip(row);
        Utilities = new UtilityButtons(row);
    }

    public CommanderPortrait Portrait { get; }

    public EncounterReadout Encounter { get; }

    public TelemetryCells Telemetry { get; }

    public ResourcePills Pills { get; }

    public RelicChipStrip Relics { get; }

    public UtilityButtons Utilities { get; }

    /// <summary>Shows <paramref name="battle"/>, and the run it is part of, <paramref name="run"/>, across the bar.</summary>
    public void Show(BattleSnapshot battle, RunSnapshot run)
    {
        Portrait.Show(run.Commander.Definition.UnitDefId, battle.CommanderUnit?.Loadout.Stage ?? PromotionStage.Base);
        ShowRun(run);
        Encounter.Show(battle);
        Telemetry.ShowHullSalvage(HullSalvageMapper.For(battle.Commander.CurrentHp, battle.Commander.MaxHp, run.Inventory.Salvage));
        Utilities.ShowDeck(RunTelemetryMapper.Deck(run.Inventory));
        Relics.Show([.. run.Inventory.Relics.Select(RunTelemetryMapper.Relic)]);
        Telemetry.ShowPhase(PhaseReading.For(battle.Flow));
        Pills.Show(ResourceReadings.For(battle));
        Telemetry.ShowWave(WaveReading.For(battle.Forecast));
        Utilities.ShowMode(BattleModeText.TopBarReading(battle.Flow.Mode));
    }

    /// <summary>Shows how far <paramref name="run"/> has come: its act and its breach depth.</summary>
    public void ShowRun(RunSnapshot run) => Telemetry.ShowRun(RunReadings.For(run));

    /// <summary>Shows the tactical-freeze button and single-tick step sibling as <paramref name="pause"/> reads them.</summary>
    public void ShowPause(PauseReading pause) => Utilities.ShowPause(pause);

    /// <summary>Tints the bar toward the commander's faction, <paramref name="factionTag"/>.</summary>
    public void ApplyTheme(string factionTag)
    {
        Color faction = AstralPalette.ForFaction(factionTag);
        _accentStrip.Color = faction;
        _barStyle.BgColor = BattleScreenPalette.TopBarTinted(faction);
        _barStyle.BorderColor = BattleScreenPalette.TopBarBorder(faction);
        Portrait.ApplyTheme(faction);
    }

    /// <summary>Applies the commander's equipped cosmetics to the top bar portrait.</summary>
    public void ApplyCosmetics(CommanderCosmeticLook cosmetics) => Portrait.ApplyCosmetics(cosmetics);
}
