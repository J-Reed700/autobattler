namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>
/// What the anomaly shrine keeps whether or not its scene is built, so that a refresh before then shows once it is: what
/// the latest refresh shows.
/// </summary>
internal sealed class AnomalyShrineState
{
    private AnomalyShrineModel? _model;

    /// <summary>Whether the shrine has been refreshed yet.</summary>
    public bool Refreshed => _model is not null;

    /// <summary>What the latest refresh shows.</summary>
    /// <exception cref="InvalidOperationException">The shrine hasn't been refreshed yet.</exception>
    public AnomalyShrineModel Shown => _model ?? throw new InvalidOperationException("The anomaly shrine hasn't been refreshed yet.");

    /// <summary>Takes what a refresh shows.</summary>
    public void Refresh(AnomalyShrineModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
    }
}
