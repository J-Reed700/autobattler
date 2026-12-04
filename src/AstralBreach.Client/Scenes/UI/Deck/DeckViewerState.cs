namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// What the deck viewer keeps whether or not its scene is built: what it was last asked to show, the open tab, the deck
/// tab's filter and the armed stash module.
/// </summary>
internal sealed class DeckViewerState
{
    private DeckViewerSource? _source;

    /// <summary>The open tab.</summary>
    public ManifestTab Tab { get; private set; } = ManifestTab.Deck;

    /// <summary>The deck tab's filter.</summary>
    public DeckFilter Filter { get; private set; } = DeckFilter.All;

    /// <summary>The stash module armed to equip.</summary>
    public StashSelection Selection { get; } = new();

    /// <summary>Whether the viewer has been asked to show anything yet.</summary>
    public bool HasSource => _source is not null;

    /// <summary>What the viewer was last asked to show.</summary>
    /// <exception cref="InvalidOperationException">The viewer hasn't been asked to show anything yet.</exception>
    public DeckViewerSource Source => _source ?? throw new InvalidOperationException("The deck viewer hasn't been shown a run yet.");

    /// <summary>Takes what the viewer is asked to show, keeping the armed module in step with the new stash.</summary>
    public void Show(DeckViewerSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
        Selection.Reconcile(source.Run.Inventory.ItemStash);
    }

    /// <summary>Opens <paramref name="tab"/>.</summary>
    public void Select(ManifestTab tab) => Tab = tab;

    /// <summary>Applies <paramref name="filter"/> to the deck tab.</summary>
    public void Select(DeckFilter filter) => Filter = filter;
}
