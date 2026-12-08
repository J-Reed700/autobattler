using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Deck;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Full-height matte obsidian tactical manifest drawer displaying the Command Deck,
/// Cybernetic Armory gear loadout, and recovered Relics.
/// </summary>
public sealed partial class DeckViewerOverlay : Control
{
    private readonly DeckViewerState _state = new();
    private LiveDeckViewer? _live;

    private readonly ArtLibrary _art;

    public DeckViewerOverlay(ArtLibrary art)
    {
        ArgumentNullException.ThrowIfNull(art);
        _art = art;
    }

    public event Action? CloseRequested;
    public event Action<RunCardId, ItemDefId>? EquipItemOnCardRequested;
    public event Action<RunCardId, ItemDefId>? UnequipItemFromCardRequested;
    public event Action<ItemDefId>? EquipItemOnCommanderRequested;
    public event Action<ItemDefId>? UnequipItemFromCommanderRequested;
    /// <summary>Asks to dress the commander in a cosmetic, or (with null) to empty its slot.</summary>
    public event Action<CommanderDefId, CosmeticSlot, CosmeticDefId?>? EquipCosmeticRequested;

    private LiveDeckViewer Live => _live ?? throw new InvalidOperationException("The deck viewer's scene has not been built yet.");

    public override void _Ready()
    {
        EnsureSceneBuilt();
        VisibilityChanged += OnVisibilityChanged;
    }

    public override void _ExitTree() => VisibilityChanged -= OnVisibilityChanged;

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        if (@event is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == Key.Escape)
        {
            GetViewport().SetInputAsHandled();
            CloseRequested?.Invoke();
            return;
        }

        if (@event is InputEventKey
            || (@event is InputEventMouseButton mb
                && mb.ButtonIndex is not (MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight)))
        {
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>
    /// Refreshes the drawer with the latest run snapshot, content catalog and the Hero cosmetics the player owns and
    /// wears, then displays it.
    /// </summary>
    public void ShowDeck(RunSnapshot snapshot, IContentCatalog catalog, HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(cosmetics);

        _state.Show(new DeckViewerSource(snapshot, catalog, cosmetics));
        EnsureSceneBuilt();
        Visible = true;
        Live.Show();
        Live.SetPreviewActive(true);
    }

    private void OnVisibilityChanged()
    {
        if (!Visible)
        {
            _state.MarkWardrobeViewedIfOpen();
        }

        _live?.SetPreviewActive(Visible);
    }

    private void EnsureSceneBuilt() => _live ??= new LiveDeckViewer(_art, this, _state, Signals());

    private DeckViewerSignals Signals() => new(
        () => CloseRequested?.Invoke(),
        (runCardId, item) => EquipItemOnCardRequested?.Invoke(runCardId, item),
        (runCardId, item) => UnequipItemFromCardRequested?.Invoke(runCardId, item),
        item => EquipItemOnCommanderRequested?.Invoke(item),
        item => UnequipItemFromCommanderRequested?.Invoke(item),
        (commander, slot, cosmetic) => EquipCosmeticRequested?.Invoke(commander, slot, cosmetic));
}
