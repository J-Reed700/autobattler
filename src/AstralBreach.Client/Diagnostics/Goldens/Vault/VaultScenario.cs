using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Vault;

/// <summary>
/// The vault golden's script. The screen is first seen as GameApp adds it, built and hidden. Each visit then enters
/// the vault afresh from the run's save on arriving there and takes one of its three spoils, which closes the vault:
/// the gear, the relic, the cache by its button and by the smoke test's hook. The last visit shows the states the
/// seeded run can't reach quickly: a column left unavailable, a deck with nothing to upgrade, and no vault at all.
/// </summary>
internal sealed class VaultScenario
{
    private const string ClaimGear = "CLAIM GEAR";
    private const string ClaimRelic = "CLAIM RELIC";
    private const string ExtractCache = "EXTRACT CACHE";
    private const string Unavailable = "UNAVAILABLE";

    // In the margin left of the dossier, below the top bar: only the screen itself lies there.
    private static readonly Vector2 Backdrop = new(16, 450);

    private readonly ReliquaryVaultView _view;
    private readonly RoomStage _stage;
    private readonly RoomSteps _steps;
    private readonly PointerSteps _pointer;

    public VaultScenario(ReliquaryVaultView view, RoomStage stage, RoomSteps steps, PointerSteps pointer)
    {
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(stage);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(pointer);
        _view = view;
        _stage = stage;
        _steps = steps;
        _pointer = pointer;
    }

    public IEnumerable<GoldenCue> Play() => Claims().Concat(MadeStates());

    private IEnumerable<GoldenCue> Claims() => RoomSteps.InOrder(
        () => RoomSteps.Look("added as GameApp adds it, before the run reaches a vault: built and hidden"),
        () => _steps.Enter("entered the vault: gear, a relic and the cache on offer"),
        () => _pointer.ClickAt(Backdrop, "a click on the backdrop beside the dossier"),
        () => _pointer.Key(Key.Escape, "Escape, which the vault leaves alone"),
        () => _pointer.Click(Button(ClaimGear, 0), "CLAIM GEAR: the gear claimed and back on the map"),
        () => _steps.Enter("entered again"),
        () => _pointer.Click(Button(ClaimRelic, 0), "CLAIM RELIC: the relic claimed and back on the map"),
        () => _steps.Enter("entered a third time"),
        () => _pointer.Click(Button(ExtractCache, 0), "EXTRACT CACHE: the cache claimed and back on the map"),
        () => _steps.Enter("entered a fourth time"),
        () => RoomSteps.Call(_view.SmokeClaimSalvageCache, "the smoke test's extract: the cache claimed and back on the map"));

    private IEnumerable<GoldenCue> MadeStates() => RoomSteps.InOrder(
        () => _steps.Enter("entered a fifth time"),
        () => _steps.Show(VaultSnapshots.NoGear(Snapshot()), "made: the vault's gear gone, its column unavailable"),
        () => _pointer.Click(Button(Unavailable, 0), "the gear column's disabled button, which does nothing"),
        () => _steps.Show(VaultSnapshots.NoRelic(Snapshot()), "made: the vault's relic gone, its column unavailable"),
        () => _steps.Show(VaultSnapshots.NothingToUpgrade(Snapshot()), "made: every deck card upgraded, so the cache offers Salvage alone"),
        () => _steps.Show(VaultSnapshots.NoVault(Snapshot()), "made: no vault in the snapshot, every column unavailable"),
        () => _steps.Show(
            VaultSnapshots.NoVault(VaultSnapshots.NothingToUpgrade(Snapshot())),
            "made: no vault and nothing to upgrade, so the sealed cache reads Salvage alone"));

    private RunSnapshot Snapshot() => _stage.Run.GetSnapshot();

    private Button Button(string label, int index) => RoomControls.Button(_view, label, index);
}
