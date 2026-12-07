using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>
/// What the deck viewer keeps whether or not its scene is built: what it was last asked to show, the open tab, the deck
/// tab's filter, the armed stash module, and cosmetics unlocked mid-run that have not yet been viewed on the Wardrobe tab.
/// </summary>
internal sealed class DeckViewerState
{
    private DeckViewerSource? _source;
    private RunId? _trackedRunId;
    private readonly HashSet<CosmeticDefId> _knownUnlocked = [];
    private readonly HashSet<CosmeticDefId> _unviewedUnlocks = [];

    /// <summary>The open tab.</summary>
    public ManifestTab Tab { get; private set; } = ManifestTab.Deck;

    /// <summary>The deck tab's filter.</summary>
    public DeckFilter Filter { get; private set; } = DeckFilter.All;

    /// <summary>The stash module armed to equip.</summary>
    public StashSelection Selection { get; } = new();

    /// <summary>Whether the viewer has been asked to show anything yet.</summary>
    public bool HasSource => _source is not null;

    /// <summary>Whether the current run has unlocked cosmetics not yet viewed in the Wardrobe tab.</summary>
    public bool HasUnviewedCosmetics => _unviewedUnlocks.Count > 0;

    /// <summary>What the viewer was last asked to show.</summary>
    /// <exception cref="InvalidOperationException">The viewer hasn't been asked to show anything yet.</exception>
    public DeckViewerSource Source => _source ?? throw new InvalidOperationException("The deck viewer hasn't been shown a run yet.");

    /// <summary>Whether <paramref name="cosmeticId"/> was unlocked mid-run and not yet viewed.</summary>
    public bool IsCosmeticNew(CosmeticDefId cosmeticId) => _unviewedUnlocks.Contains(cosmeticId);

    /// <summary>Takes what the viewer is asked to show, keeping the armed module and unviewed unlocks in step.</summary>
    public void Show(DeckViewerSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
        Selection.Reconcile(source.Run.Inventory.ItemStash);
        TrackUnlocks(source);
    }

    /// <summary>Opens <paramref name="tab"/>, clearing unviewed badges once the player leaves the Wardrobe tab.</summary>
    public void Select(ManifestTab tab)
    {
        if (Tab == ManifestTab.Wardrobe && tab != ManifestTab.Wardrobe)
        {
            _unviewedUnlocks.Clear();
        }

        Tab = tab;
    }

    /// <summary>Applies <paramref name="filter"/> to the deck tab.</summary>
    public void Select(DeckFilter filter) => Filter = filter;

    /// <summary>Marks any newly unlocked cosmetics as viewed (called when closing the overlay after viewing Wardrobe).</summary>
    public void MarkWardrobeViewedIfOpen()
    {
        if (Tab == ManifestTab.Wardrobe)
        {
            _unviewedUnlocks.Clear();
        }
    }

    private void TrackUnlocks(DeckViewerSource source)
    {
        RunId runId = source.Run.Settings.RunId;
        if (_trackedRunId != runId)
        {
            _trackedRunId = runId;
            _knownUnlocked.Clear();
            _unviewedUnlocks.Clear();
            foreach (CosmeticDefId id in source.Cosmetics.UnlockedIds)
            {
                _knownUnlocked.Add(id);
            }

            return;
        }

        foreach (CosmeticDefId id in source.Cosmetics.UnlockedIds)
        {
            if (_knownUnlocked.Add(id))
            {
                _unviewedUnlocks.Add(id);
            }
        }
    }
}
