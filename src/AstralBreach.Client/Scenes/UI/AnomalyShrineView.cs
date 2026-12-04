using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Shrine;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Atmospheric Anomaly Shrine dossier displaying narrative lore via clickable GlossaryRichText,
/// Hull HP / Salvage telemetry, and matte tactical choice cards with risk/reward mono summaries.
/// </summary>
public sealed partial class AnomalyShrineView : Control
{
    private readonly AnomalyShrineState _state = new();
    private LiveAnomalyShrine? _live;

    private readonly ArtLibrary _art;

    public AnomalyShrineView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<int>? ChoiceSelected;

    private LiveAnomalyShrine Live => _live ?? throw new InvalidOperationException("The anomaly shrine's scene has not been built yet.");

    public override void _Ready()
    {
        EnsureSceneBuilt();
        if (_state.Refreshed)
        {
            Live.Show();
        }
    }

    public void Refresh(RunSnapshot snapshot, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);

        _state.Refresh(AnomalyShrineMapper.Map(snapshot));
        EnsureSceneBuilt();
        Live.Show();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveAnomalyShrine(_art, this, _state, choiceIndex => ChoiceSelected?.Invoke(choiceIndex));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses CHOOSE on the choice at <paramref name="choiceIndex"/>.</summary>
    internal void SmokeChoose(int choiceIndex) => ChoiceSelected?.Invoke(choiceIndex);
}
