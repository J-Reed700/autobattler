using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>
/// What the act map keeps whether or not its scene is built: the run it was last asked to show, and the room outcome
/// whose toast the player dismissed.
/// </summary>
internal sealed class ActMapState
{
    private ActMapSource? _source;

    /// <summary>Whether the map has been asked to show a run yet.</summary>
    public bool HasSource => _source is not null;

    /// <summary>What the map was last asked to show.</summary>
    /// <exception cref="InvalidOperationException">The map hasn't been asked to show a run yet.</exception>
    public ActMapSource Source => _source ?? throw new InvalidOperationException("The act map hasn't been shown a run yet.");

    /// <summary>Whether the last run the map was asked to show starts a new run or moves to another act.</summary>
    public bool ShowsNewAct { get; private set; }

    /// <summary>The room outcome whose toast the player dismissed: it shows no toast while the run reports it.</summary>
    public RoomOutcomeSnapshot? DismissedOutcome { get; private set; }

    /// <summary>The player's hero cosmetics, used to style the header badge and commander map pin.</summary>
    public HeroCosmeticsSnapshot Cosmetics { get; private set; } = HeroCosmeticsSnapshot.Empty;

    /// <summary>Takes what the map is asked to show.</summary>
    public void Show(ActMapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        bool newRun = _source is not null && _source.Run.Settings.RunId != source.Run.Settings.RunId;
        bool newAct = _source is not null && _source.Run.Progress.ActNumber != source.Run.Progress.ActNumber;
        ShowsNewAct = newRun || newAct;
        if (ShowsNewAct)
        {
            DismissedOutcome = null;
        }

        _source = source;
    }

    /// <summary>Updates the hero cosmetics displayed on the map HUD and commander pin.</summary>
    public void SetCosmetics(HeroCosmeticsSnapshot cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        Cosmetics = cosmetics;
    }

    /// <summary>Dismisses the toast of the room outcome the run now reports.</summary>
    /// <exception cref="InvalidOperationException">The map hasn't been asked to show a run yet.</exception>
    public void DismissToast() => DismissedOutcome = Source.Run.Progress.LastOutcome;
}
