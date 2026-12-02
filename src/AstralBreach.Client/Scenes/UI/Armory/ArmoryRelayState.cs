using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// What the armory keeps whether or not its scene is built, so that a refresh before then shows once it is: the run the
/// latest refresh was given, whose act, hull and Salvage the top bar reads from it, and what that refresh shows.
/// </summary>
internal sealed class ArmoryRelayState
{
    private RunSnapshot? _run;
    private ArmoryRelayModel? _model;

    /// <summary>Whether the armory has been refreshed yet.</summary>
    public bool Refreshed => _model is not null;

    /// <summary>The run the latest refresh was given.</summary>
    /// <exception cref="InvalidOperationException">The armory hasn't been refreshed yet.</exception>
    public RunSnapshot Run => _run ?? throw NotRefreshed();

    /// <summary>What the latest refresh shows.</summary>
    /// <exception cref="InvalidOperationException">The armory hasn't been refreshed yet.</exception>
    public ArmoryRelayModel Shown => _model ?? throw NotRefreshed();

    /// <summary>Takes the run a refresh was given and what it shows.</summary>
    public void Refresh(RunSnapshot run, ArmoryRelayModel model)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(model);
        _run = run;
        _model = model;
    }

    private static InvalidOperationException NotRefreshed() => new("The armory hasn't been refreshed yet.");
}
