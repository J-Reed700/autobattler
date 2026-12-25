namespace AstralBreach.Client.Scenes.UI.Market;

/// <summary>
/// What the market keeps whether or not its scene is built, so that a refresh before then shows once it is: what the
/// latest refresh shows, and whether the Chassis Purge's deck picker is open.
/// </summary>
internal sealed class VoidMarketState
{
    private VoidMarketModel? _model;

    /// <summary>Whether the deck picker is open.</summary>
    public bool PickerOpen { get; private set; }

    /// <summary>Whether the market has been refreshed yet.</summary>
    public bool Refreshed => _model is not null;

    /// <summary>What the latest refresh shows.</summary>
    /// <exception cref="InvalidOperationException">The market hasn't been refreshed yet.</exception>
    public VoidMarketModel Shown => _model ?? throw new InvalidOperationException("The market hasn't been refreshed yet.");

    /// <summary>Takes what a refresh shows. An unavailable purge shuts the picker; otherwise it stays as it was.</summary>
    public void Refresh(VoidMarketModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        _model = model;
        if (!model.Purge.ToggleEnabled)
        {
            PickerOpen = false;
        }
    }

    /// <summary>Opens the picker, or shuts it if open, unless the purge cannot be toggled.</summary>
    /// <exception cref="InvalidOperationException">The market hasn't been refreshed yet.</exception>
    public void TogglePicker()
    {
        if (Shown.Purge.ToggleEnabled)
        {
            PickerOpen = !PickerOpen;
        }
    }

    public void ClosePicker() => PickerOpen = false;
}
