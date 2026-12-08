using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Leaderboard;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>
/// The title's built scene: its backdrop, banner and commander cards, the run configuration bar with its launch row,
/// and the hero wardrobe over them. It shows what the title's state holds, and turns the player's picks
/// into the state and the title's signals.
/// </summary>
internal sealed class LiveTitle
{
    private readonly TitleState _state;
    private readonly TitleSignals _signals;
    private readonly CommanderGrid _commanders;
    private readonly CombatProtocolColumn _protocol;
    private readonly SectorSeedColumn _seed;
    private readonly BreachDepthColumn _depth;
    private readonly TitleActionRow _actions;
    private readonly HeroWardrobeModal _wardrobe;

    /// <summary>Builds the title's scene into <paramref name="title"/>, with no commanders yet and the wardrobe closed.</summary>
    public LiveTitle(ArtLibrary art, Control title, TitleState state, TitleSignals signals)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        _signals = signals;
        title.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        title.MouseFilter = Control.MouseFilterEnum.Stop;

        Control backdrop = AstralUiKit.CreateBackdropLayer(
            art,
            "bg_title_citadel",
            AstralPalette.VoidBg,
            scrimAlpha: 0.42f);
        title.AddChild(backdrop);

        VBoxContainer page = new TitlePage(title).Column;
        TitleBanner.AddTo(page);
        _commanders = new CommanderGrid(art, page, SelectCommander);
        var config = new RunConfigPanel(page);
        _protocol = new CombatProtocolColumn(config.Strip, SelectMode);
        config.AddRule();
        _seed = new SectorSeedColumn(config.Strip, SectorSeed.Text(state.Seed), RollSeed);
        config.AddRule();
        _depth = new BreachDepthColumn(config.Strip, AdjustBreachDepth);
        _actions = new TitleActionRow(config.Column, Embark, signals.ContinueRun, signals.OpenLeaderboard, OpenWardrobe);

        _wardrobe = new HeroWardrobeModal(art, title, Dress);
    }

    /// <summary>Whether the hero wardrobe is open over the title.</summary>
    public bool AnyModalOpen => _wardrobe.IsOpen;

    /// <summary>
    /// Shows everything the state holds: the commanders, the run's settings, the launch row and the player's progress.
    /// </summary>
    public void ShowConfigured()
    {
        _wardrobe.Close();
        _commanders.Show(CommanderCardMapper.Roster(_state.Catalog, _state.Meta.Records, _state.Meta.Cosmetics), _state.Commander);
        _protocol.Show(RunSetupMapper.Protocol(_state.Mode));
        _depth.Show(RunSetupMapper.Depth(_state.BreachDepth));
        _actions.ShowContinue(_state.HasSavedRun);
        ShowMeta();
    }

    /// <summary>Updates commander, mode, seed field, and depth controls after applying a loaded setup.</summary>
    public void ShowAppliedSetup()
    {
        _commanders.ShowSelected(_state.Commander);
        _protocol.Show(RunSetupMapper.Protocol(_state.Mode));
        _seed.ShowSeed(SectorSeed.Text(_state.Seed));
        _depth.Show(RunSetupMapper.Depth(_state.BreachDepth));
    }

    /// <summary>Redraws the wardrobe and the action row button tallies from the player's progress.</summary>
    public void ShowMeta()
    {
        MetaSnapshot meta = _state.Meta;
        _actions.ShowLeaderboard(LeaderboardButtonText.ForTitle(meta.Records));
        _actions.ShowWardrobe(HeroWardrobeMapper.ButtonText(_state.Catalog, meta.Cosmetics));
        _commanders.RefreshCosmetics(_state.Catalog, meta.Cosmetics);
        _wardrobe.Show(HeroWardrobeMapper.Map(_state.Catalog, meta.Cosmetics, _state.Commander), _state.Catalog, meta.Cosmetics);
    }

    /// <summary>Closes the modal on top: the wardrobe.</summary>
    public void CloseTopModal() => _wardrobe.Close();

    /// <summary>Puts <paramref name="seedText"/> in the seed field, as typing it would.</summary>
    public void TypeSeed(string seedText) => _seed.ShowSeed(seedText);

    /// <summary>Embarks as EMBARK does: with the picks, and the seed the field holds.</summary>
    public void Embark() =>
        _signals.StartRun(_state.Commander, _state.Mode, SectorSeed.Parse(_seed.Text, _state.Seed), _state.BreachDepth);

    private void SelectCommander(CommanderDefId commander)
    {
        _state.SelectCommander(commander);
        _commanders.ShowSelected(_state.Commander);
    }

    private void SelectMode(BattleModeKind mode)
    {
        _state.SelectMode(mode);
        _protocol.Show(RunSetupMapper.Protocol(_state.Mode));
    }

    private void AdjustBreachDepth(int delta)
    {
        _state.AdjustBreachDepth(delta);
        _depth.Show(RunSetupMapper.Depth(_state.BreachDepth));
    }

    private void RollSeed()
    {
        _state.UseSeed(SectorSeed.Roll(Random.Shared));
        _seed.ShowSeed(SectorSeed.Text(_state.Seed));
    }

    private void OpenWardrobe()
    {
        HeroCosmeticsSnapshot cosmetics = _state.Meta.Cosmetics;
        _wardrobe.Show(HeroWardrobeMapper.Map(_state.Catalog, cosmetics, _state.Commander), _state.Catalog, cosmetics);
        _wardrobe.Open();
    }

    private void Dress(CosmeticSlot slot, CosmeticDefId? cosmetic) => _signals.Dress(_state.Commander, slot, cosmetic);
}
