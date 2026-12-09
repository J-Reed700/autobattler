using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.ActTransition;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Cinematic AAA Act transition interstitial displayed after conquering an Act Boss.
/// Presents stark chapter completion typography, a Boss Relic dossier selection vault,
/// bonus Hero Cosmetic Trophy drops, compact Act Readiness telemetry, and the Advance CTA.
/// </summary>
public sealed partial class ActTransitionScreen : Control
{
    private readonly ActTransitionState _state = new();
    private LiveActTransition? _live;

    private readonly ArtLibrary _art;

    public ActTransitionScreen(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<RelicDefId>? RelicSelected;
    public event Action? ProceedToNextActRequested;
    /// <summary>Asks to extract at a threshold that offers it and claim the victory the run has earned there.</summary>
    public event Action? ExtractRequested;
    /// <summary>Asks to dress the commander in a cosmetic, or (with null) to empty its slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    private LiveActTransition Live => _live ?? throw new InvalidOperationException("The act transition's scene has not been built yet.");

    public override void _Ready()
    {
        EnsureSceneBuilt();
        if (_state.Refreshed)
        {
            Live.Show();
        }
    }

    /// <summary>
    /// Refreshes the transition screen with the latest run snapshot, content catalog, and the Hero cosmetics the player
    /// owns and wears.
    /// </summary>
    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);

        _state.Refresh(ActTransitionMapper.Map(snapshot, catalog), catalog, cosmetics);
        EnsureSceneBuilt();
        Live.Show();
    }

    /// <summary>Redraws the boss trophy as the commander now wears it.</summary>
    public void RefreshHeroCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _state.Dress(cosmetics);
        _live?.RefreshHeroCosmetics(cosmetics);
    }

    private void EnsureSceneBuilt() => _live ??= new LiveActTransition(_art, this, _state, Signals());

    private ActTransitionSignals Signals() => new(
        relicId => RelicSelected?.Invoke(relicId),
        () => ProceedToNextActRequested?.Invoke(),
        () => ExtractRequested?.Invoke(),
        (commander, slot, cosmetic) => EquipCosmeticRequested?.Invoke(commander, slot, cosmetic));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses the claim button of the offered relic <paramref name="relicId"/>.</summary>
    internal void SmokeClaimRelic(RelicDefId relicId) => RelicSelected?.Invoke(relicId);

    /// <summary>Presses the proceed-to-next-act button.</summary>
    internal void SmokeProceed() => ProceedToNextActRequested?.Invoke();

    /// <summary>Presses the extract button at a threshold that offers extraction.</summary>
    internal void SmokeExtract() => ExtractRequested?.Invoke();
}
