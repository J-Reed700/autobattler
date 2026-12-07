using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Owns the primary screens and modal overlays mounted under <see cref="GameApp"/>.</summary>
internal sealed class GameAppScreens
{
    public TitleScreen Title { get; }
    public ActMapScreen ActMap { get; }
    public BattleScreen Battle { get; }
    public ForgeCampView ForgeCamp { get; }
    public VoidMarketView VoidMarket { get; }
    public AnomalyShrineView AnomalyShrine { get; }
    public ReliquaryVaultView ReliquaryVault { get; }
    public ArmoryRelayView ArmoryRelay { get; }
    public ActTransitionScreen ActTransition { get; }
    public RunEndScreen RunEnd { get; }
    public LeaderboardOverlay Leaderboard { get; }
    public DeckViewerOverlay DeckOverlay { get; }
    public GlossaryStackOverlay GlossaryOverlay { get; }

    public GameAppScreens(Control host, ArtLibrary art)
    {
        Title = AddScreen(host, new TitleScreen(art) { Name = "TitleScreen" });
        ActMap = AddScreen(host, new ActMapScreen(art) { Name = "ActMapScreen" });
        Battle = AddScreen(host, new BattleScreen(art) { Name = "BattleScreen" });
        ForgeCamp = AddScreen(host, new ForgeCampView(art) { Name = "ForgeCampView" });
        VoidMarket = AddScreen(host, new VoidMarketView(art) { Name = "VoidMarketView" });
        AnomalyShrine = AddScreen(host, new AnomalyShrineView(art) { Name = "AnomalyShrineView" });
        ReliquaryVault = AddScreen(host, new ReliquaryVaultView(art) { Name = "ReliquaryVaultView" });
        ArmoryRelay = AddScreen(host, new ArmoryRelayView(art) { Name = "ArmoryRelayView" });
        ActTransition = AddScreen(host, new ActTransitionScreen(art) { Name = "ActTransitionScreen" });
        RunEnd = AddScreen(host, new RunEndScreen(art) { Name = "RunEndScreen" });
        Leaderboard = AddScreen(host, new LeaderboardOverlay(art) { Name = "LeaderboardOverlay", ZIndex = 190 });
        DeckOverlay = AddScreen(host, new DeckViewerOverlay(art) { Name = "DeckViewerOverlay", ZIndex = 200 });

        // Mount GlossaryStackOverlay last so reverse-tree _UnhandledInput intercepts Esc/RMB before other screens.
        GlossaryOverlay = AddScreen(host, new GlossaryStackOverlay { Name = "GlossaryStackOverlay", ZIndex = 300 });
    }

    public void HideAll()
    {
        GlossaryOverlay.CloseAll();
        Title.Visible = false;
        ActMap.Visible = false;
        Battle.Visible = false;
        ForgeCamp.Visible = false;
        VoidMarket.Visible = false;
        AnomalyShrine.Visible = false;
        ReliquaryVault.Visible = false;
        ArmoryRelay.Visible = false;
        ActTransition.Visible = false;
        RunEnd.Visible = false;
        Leaderboard.Visible = false;
        DeckOverlay.Visible = false;
    }

    public void RefreshMeta(MetaSnapshot meta, IContentCatalog catalog, Action redrawOpenDeck)
    {
        Title.RefreshMeta(meta);
        ActMap.RefreshHeroCosmetics(meta.Cosmetics);
        Battle.RefreshHeroCosmetics(meta.Cosmetics);
        ActTransition.RefreshHeroCosmetics(meta.Cosmetics);
        RunEnd.RefreshHeroCosmetics(meta.Cosmetics);
        Leaderboard.RefreshMeta(meta, catalog);
        if (DeckOverlay.Visible)
        {
            redrawOpenDeck();
        }
    }

    private static T AddScreen<T>(Control host, T screen) where T : Control
    {
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.Visible = false;
        host.AddChild(screen);
        return screen;
    }
}
