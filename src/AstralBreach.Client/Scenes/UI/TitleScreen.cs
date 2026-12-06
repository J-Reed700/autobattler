using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Title;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Title &amp; New-Run setup screen with Commander selection, clickable GlossaryRichText descriptions,
/// Battle Mode toggle, Seed entry, Breach Depth selector, Leaderboard overlay, and Continue Save support.
/// </summary>
public sealed partial class TitleScreen : Control
{
    private readonly TitleState _state = new();
    private LiveTitle? _live;

    private readonly ArtLibrary _art;

    public TitleScreen(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action<CommanderDefId, BattleModeKind, ulong, int>? StartRunRequested;
    public event Action? ContinueRunRequested;
    public event Action? OpenLeaderboardRequested;
    /// <summary>Asks to dress a commander in a cosmetic, or (with null) to empty its slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    // The built scene, which the smoke seam drives.
    private LiveTitle Live => _live ?? throw new InvalidOperationException("Title UI has not been built yet.");

    public override void _Ready() => EnsureSceneBuilt();

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && _live is { AnyModalOpen: true } live)
        {
            live.CloseTopModal();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>Sets the title screen up with the commanders to offer, whether a run can be continued, and the player's progress.</summary>
    public void Configure(IContentCatalog catalog, bool hasSavedRun, MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(meta);
        _state.Configure(catalog, hasSavedRun, meta);
        EnsureSceneBuilt();
        Live.ShowConfigured();
    }

    /// <summary>Redraws the wardrobe and leaderboard tally from the player's progress as it now stands.</summary>
    public void RefreshMeta(MetaSnapshot meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        _state.RefreshMeta(meta);
        _live?.ShowMeta();
    }

    /// <summary>Loads an expedition setup (commander, mode, seed, depth) onto the Title Screen controls.</summary>
    public void ApplyRunSetup(CommanderDefId commanderId, BattleModeKind mode, ulong seed, int breachDepth)
    {
        _state.ApplySetup(commanderId, mode, seed, breachDepth);
        _live?.ShowAppliedSetup();
    }

    private void EnsureSceneBuilt() => _live ??= new LiveTitle(_art, this, _state, Signals());

    private TitleSignals Signals() => new(
        (commander, mode, seed, depth) => StartRunRequested?.Invoke(commander, mode, seed, depth),
        () => ContinueRunRequested?.Invoke(),
        () => OpenLeaderboardRequested?.Invoke(),
        (commander, slot, cosmetic) => EquipCosmeticRequested?.Invoke(commander, slot, cosmetic));

    // Smoke-test seam (Diagnostics/SmokeTestDriver): each member does exactly what the matching control does.
    // Keep them working when this screen is refactored; tools/smoke.sh depends on them.

    /// <summary>Types <paramref name="seed"/> into the seed field and presses EMBARK with the current selections.</summary>
    internal void SmokeEmbark(ulong seed)
    {
        LiveTitle live = Live;
        live.TypeSeed(seed.ToString(CultureInfo.InvariantCulture));
        live.Embark();
    }

    /// <summary>Presses CONTINUE SAVED RUN; throws when that button is hidden because no save exists.</summary>
    internal void SmokeContinue()
    {
        if (!_state.HasSavedRun)
        {
            throw new InvalidOperationException("CONTINUE SAVED RUN is unavailable: the title reports no saved run.");
        }

        ContinueRunRequested?.Invoke();
    }
}
