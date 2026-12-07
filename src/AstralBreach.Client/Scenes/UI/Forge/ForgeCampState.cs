namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// What the forge keeps whether or not its scene is built, so that a refresh before then shows once it is: what the
/// latest refresh shows, and the player's picks on it.
/// </summary>
internal sealed class ForgeCampState
{
    private ForgeCampModel? _model;

    public ForgeSelection Selection { get; } = new();

    /// <summary>Whether the forge has been refreshed yet.</summary>
    public bool Refreshed => _model is not null;

    /// <summary>What the latest refresh shows.</summary>
    /// <exception cref="InvalidOperationException">The forge hasn't been refreshed yet.</exception>
    public ForgeCampModel Shown => _model ?? throw new InvalidOperationException("The forge hasn't been refreshed yet.");

    /// <summary>Takes what a refresh shows, which drops the picks made on the last one and selects the first Ascension tribute.</summary>
    public void Refresh(ForgeCampModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
        Selection.Clear();
        if (model.Ascension is { Offers.Count: > 0 } ascension)
        {
            Selection.PickAscendTribute(ascension.Offers[0].Tribute);
        }
    }
}
