using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// The act transition's built scene: the next act's backdrop, and a centered column holding the chapter header, the
/// sanctum vault, the boss trophy, the readiness strip and the proceed button. It shows what the act transition's state
/// holds, and forwards the player's claim, dressing and departure as its signals.
/// </summary>
internal sealed class LiveActTransition
{
    private readonly ActTransitionState _state;
    private readonly SwitchableBackdrop _backdrop;
    private readonly TransitionHeader _header;
    private readonly VoidPortalRiftBanner _voidPortal;
    private readonly TransitionRelicVault _vault;
    private readonly CosmeticTrophyShowcase _cosmeticTrophy;
    private readonly ReadinessStrip _readiness;
    private readonly ProceedButtonRow _proceed;

    /// <summary>Builds the act transition's scene into <paramref name="screen"/>.</summary>
    public LiveActTransition(ArtLibrary art, Control screen, ActTransitionState state, ActTransitionSignals signals)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(signals);
        _state = state;
        screen.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        screen.MouseFilter = Control.MouseFilterEnum.Stop;

        _backdrop = new SwitchableBackdrop(art, scrimAlpha: 0.46f);
        screen.AddChild(_backdrop.Host);
        // Until the first refresh, the backdrop of the first transition's target act.
        _backdrop.Show(StarChartTheme.GetActBackdropKey(2));

        VBoxContainer rootCol = AddRootColumn(screen);
        _header = new TransitionHeader(rootCol);
        _voidPortal = new VoidPortalRiftBanner(rootCol);
        _vault = new TransitionRelicVault(art, rootCol, signals.ClaimRelic);

        _cosmeticTrophy = new CosmeticTrophyShowcase(art, CosmeticText.ActBossDropHeader);
        _cosmeticTrophy.EquipCosmeticRequested += (commander, slot, cosmetic) => signals.Equip(commander, slot, cosmetic);
        rootCol.AddChild(_cosmeticTrophy);

        _readiness = new ReadinessStrip(rootCol);
        _proceed = new ProceedButtonRow(rootCol, signals.Proceed, signals.Extract);
    }

    /// <summary>Shows what the state holds.</summary>
    public void Show()
    {
        ActTransitionModel transition = _state.Shown;
        _backdrop.Show(transition.BackdropKey);
        _header.Show(transition.Header);
        _voidPortal.Show(transition.Threshold.Kind);
        _vault.Show(transition.Vault);
        _cosmeticTrophy.ShowTrophy(transition.Trophy, transition.CommanderId, _state.Catalog, _state.Cosmetics);
        _readiness.Show(transition.Readiness);
        _proceed.Show(transition.Threshold);
    }

    /// <summary>Redraws the boss trophy as the commander now wears <paramref name="cosmetics"/>.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics) => _cosmeticTrophy.RefreshHeroCosmetics(cosmetics);

    // The scroll the content sits in, padded, centered, and the column its sections stack in.
    private static VBoxContainer AddRootColumn(Control screen)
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
        outerMargin.AddThemeConstantOverride("margin_left", 64);
        outerMargin.AddThemeConstantOverride("margin_right", 64);
        outerMargin.AddThemeConstantOverride("margin_top", 36);
        outerMargin.AddThemeConstantOverride("margin_bottom", 36);
        scroll.AddChild(outerMargin);

        var center = new CenterContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        outerMargin.AddChild(center);

        var rootCol = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(940f, 0f),
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        rootCol.AddThemeConstantOverride("separation", 22);
        center.AddChild(rootCol);
        return rootCol;
    }
}
