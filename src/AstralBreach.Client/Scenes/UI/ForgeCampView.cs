using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Forge Camp screen offering 3 actions: Repair Hull (worded by <see cref="ForgeCampText"/>), Upgrade Schematic (each
/// card's cost change, worded by <see cref="CardUpgradeText"/>), and Enchant Chassis (bind an Enchantment to a Unit/Banner).
/// </summary>
public sealed partial class ForgeCampView : Control
{
    private readonly ForgeCampState _state = new();
    private LiveForgeCamp? _live;

    private readonly ArtLibrary _art;

    public ForgeCampView(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action? RestRequested;
    public event Action<RunCardId>? UpgradeCardRequested;
    public event Action<RunCardId, EnchantmentDefId>? EnchantCardRequested;

    private LiveForgeCamp Live => _live ?? throw new InvalidOperationException("The forge's scene has not been built yet.");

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

        _state.Refresh(ForgeCampMapper.Map(snapshot.Commander, snapshot.Inventory, catalog));
        EnsureSceneBuilt();
        Live.Show();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveForgeCamp(_art, this, _state, Signals());

    private ForgeCampSignals Signals() => new(
        () => RestRequested?.Invoke(),
        runCardId => UpgradeCardRequested?.Invoke(runCardId),
        (runCardId, enchantment) => EnchantCardRequested?.Invoke(runCardId, enchantment));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Presses REPAIR HULL.</summary>
    internal void SmokeRest() => RestRequested?.Invoke();
}
