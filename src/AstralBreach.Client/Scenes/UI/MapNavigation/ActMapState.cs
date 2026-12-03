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

    /// <summary>Whether the last run the map was asked to show stands in another act than the one before it.</summary>
    public bool ShowsNewAct { get; private set; }

    /// <summary>The room outcome whose toast the player dismissed: it shows no toast while the run reports it.</summary>
    public RoomOutcomeSnapshot? DismissedOutcome { get; private set; }

    /// <summary>Takes what the map is asked to show.</summary>
    public void Show(ActMapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        ShowsNewAct = _source is not null && _source.Run.Progress.ActNumber != source.Run.Progress.ActNumber;
        _source = source;
    }

    /// <summary>Dismisses the toast of the room outcome the run now reports.</summary>
    /// <exception cref="InvalidOperationException">The map hasn't been asked to show a run yet.</exception>
    public void DismissToast() => DismissedOutcome = Source.Run.Progress.LastOutcome;
}
